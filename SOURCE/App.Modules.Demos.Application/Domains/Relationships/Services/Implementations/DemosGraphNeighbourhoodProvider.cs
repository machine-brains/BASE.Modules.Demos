using App.Modules.Demos.Domain.Domains.Beliefs.Repositories;
using App.Modules.Demos.Domain.Domains.Creators.Repositories;
using App.Modules.Demos.Domain.Domains.Creations.Repositories;
using App.Modules.Demos.Domain.Domains.Creations.Structures.AtRest.Models;
using App.Modules.Demos.Domain.Domains.Discoverers.Structures.AtRest;
using App.Modules.Demos.Domain.Domains.Discoverers.Repositories;
using App.Modules.Demos.Domain.Domains.Discoveries.Repositories;
using App.Modules.Demos.Domain.Domains.Discoveries.Structures.AtRest.Entities;
using App.Modules.Demos.Domain.Domains.Relationships.Repositories;
using App.Modules.Demos.Domain.Domains.Influences.Structures.Entities;
using App.Modules.Demos.Domain.Domains.Beliefs.Models;
using App.Modules.Demos.Constants;
using App.Modules.Sys.Application.Domains.Users.Context.Services;
using App.Modules.Sys.Shared.Domains.AccessControl.Models.Enums;
using App.Modules.Sys.Shared.Domains.AccessControl.Services;
using App.Modules.Sys.Substrate.Domains.Graphs.Models;
using App.Modules.Sys.Substrate.Domains.Graphs.Services;
using Microsoft.EntityFrameworkCore;

namespace App.Modules.Demos.Application.Domains.Relationships.Services.Implementations
{
	/// <summary>Relational Demos provider for the shared Graph Data Agent.</summary>
	/// <remarks>
	/// Profile, discovery and creation tables remain Demos-owned BREAD resources.
	/// This provider projects their authorized relational relationships into
	/// qualified graph nodes and typed edges; it does not create a universal
	/// relationship table or make Graph CRUD the owner of child records.
	/// </remarks>
	public sealed class DemosGraphNeighbourhoodProvider : IGraphNeighbourhoodProvider, IGraphNeighbourhoodProviderWarmUp
	{
		private const string ProviderIdentityKey = "demos.relational@1.0";
		private const string DiscovererSourceKey = "dataSource!demos.discoverer-profile@1.0";
		private const string CreatorSourceKey = "dataSource!demos.creator-profile@1.0";
		private const string BelieverSourceKey = "dataSource!demos.believer-profile@1.0";
		private const string DiscoverySourceKey = "dataSource!demos.discovery@1.0";
		private const string CreationSourceKey = "dataSource!demos.creation@1.0";

		private readonly IDiscovererProfileRepository discoverers;
		private readonly ICreatorProfileRepository creators;
		private readonly IBelieverProfileRepository believers;
		private readonly IDiscoveryRepository discoveries;
		private readonly ICreationRepository creations;
		private readonly IInfluenceRepository influences;
		private readonly IPermissionEvaluationService permissionEvaluation;
		private readonly IUserContextService userContext;

		/// <summary>Initializes the Demos relational graph provider.</summary>
		public DemosGraphNeighbourhoodProvider(
			IDiscovererProfileRepository discoverers,
			ICreatorProfileRepository creators,
			IBelieverProfileRepository believers,
			IDiscoveryRepository discoveries,
			ICreationRepository creations,
			IInfluenceRepository influences,
			IPermissionEvaluationService permissionEvaluation,
			IUserContextService userContext)
		{
			this.discoverers = discoverers;
			this.creators = creators;
			this.believers = believers;
			this.discoveries = discoveries;
			this.creations = creations;
			this.influences = influences;
			this.permissionEvaluation = permissionEvaluation;
			this.userContext = userContext;
		}

		/// <inheritdoc />
		public string ProviderKey => ProviderIdentityKey;

		/// <inheritdoc />
		public GraphProviderCapabilities Capabilities { get; } = new(
			[DiscovererSourceKey, CreatorSourceKey, BelieverSourceKey],
			[DiscovererSourceKey, CreatorSourceKey, BelieverSourceKey, DiscoverySourceKey, CreationSourceKey],
			["discovered", "created", "historical-influence"],
			[GraphRelationshipLayer.Containment, GraphRelationshipLayer.Semantic],
			false,
			false,
			"partial-on-provider-failure",
			1,
			100,
			200,
			addressableEntityTypeKeys: [DiscovererSourceKey, CreatorSourceKey, BelieverSourceKey]);

		/// <inheritdoc />
		public bool Supports(GraphRecordReference reference)
		{
			return reference.SourceKey is DiscovererSourceKey or CreatorSourceKey or BelieverSourceKey;
		}

		/// <inheritdoc />
		/// <remarks>
		/// Three reads, whatever the number of seeds or neighbours: every influence within two steps of the seeds (the
		/// seeds' own become edges; their neighbours' own are only counted), every profile those influences name across the
		/// three profile tables, and every discovery and creation of those profiles. Each read is one SQL statement with an
		/// <c>IN (...)</c> over ids already known, so the cost does not grow with one query per node. The permission check
		/// reads the caller's permission set once and tests all four permissions against it.
		/// </remarks>
		public async Task<GraphNeighbourhoodResult> ReadAsync(
			GraphNeighbourhoodRequest request,
			CancellationToken cancellationToken = default)
		{
			Guid[] seedIds = request.Seeds
				.Where(this.Supports)
				.Select(seed => Guid.Parse(seed.Id))
				.Distinct()
				.ToArray();
			if (seedIds.Length == 0)
			{
				throw new InvalidOperationException("The Demos graph provider received no Demos seeds.");
			}
			if (!this.userContext.IsAuthenticated || !await this.CanReadGraphAsync(cancellationToken).ConfigureAwait(false))
			{
				throw new UnauthorizedAccessException("The current principal cannot read the Demos graph projection.");
			}

			// Read 1: the seeds' influences, and the influences of every profile one step away (for their counts).
			IQueryable<Influence> touchingSeeds = this.influences.Query()
				.Where(item => seedIds.Contains(item.InfluencerProfileId) || seedIds.Contains(item.InfluencedProfileId));
			IQueryable<Guid> oneStep = touchingSeeds.Select(item => item.InfluencerProfileId)
				.Concat(touchingSeeds.Select(item => item.InfluencedProfileId));
			List<Influence> influenceRows = await this.influences.Query()
				.Where(item => oneStep.Contains(item.InfluencerProfileId) || oneStep.Contains(item.InfluencedProfileId))
				.ToListAsync(cancellationToken);
			Guid[] wantedProfileIds = influenceRows
				.Where(row => seedIds.Contains(row.InfluencerProfileId) || seedIds.Contains(row.InfluencedProfileId))
				.SelectMany(row => new[] { row.InfluencerProfileId, row.InfluencedProfileId })
				.Concat(seedIds)
				.Distinct()
				.ToArray();

			// Read 2: the seeds and their neighbours, from whichever profile table holds each.
			var profileRows = await this.discoverers.Query()
				.Where(item => wantedProfileIds.Contains(item.Id))
				.Select(item => new { SourceKey = DiscovererSourceKey, item.Id, item.Title, item.Description })
				.Concat(this.creators.Query()
					.Where(item => wantedProfileIds.Contains(item.Id))
					.Select(item => new { SourceKey = CreatorSourceKey, item.Id, item.Title, item.Description }))
				.Concat(this.believers.Query()
					.Where(item => wantedProfileIds.Contains(item.Id))
					.Select(item => new { SourceKey = BelieverSourceKey, item.Id, item.Title, item.Description }))
				.ToListAsync(cancellationToken);
			Guid[] answerProfileIds = profileRows.Select(row => row.Id).Distinct().ToArray();
			HashSet<Guid> seedProfileIds = profileRows.Where(row => seedIds.Contains(row.Id)).Select(row => row.Id).ToHashSet();

			// Read 3: what each of those profiles discovered or created; the seeds' are drawn, the rest only counted.
			var childRows = await this.discoveries.Query()
				.Where(item => answerProfileIds.Contains(item.DiscovererProfileId))
				.Select(item => new { SourceKey = DiscoverySourceKey, item.Id, OwnerId = item.DiscovererProfileId, item.Title, item.Description })
				.Concat(this.creations.Query()
					.Where(item => answerProfileIds.Contains(item.CreatorProfileId))
					.Select(item => new { SourceKey = CreationSourceKey, item.Id, OwnerId = item.CreatorProfileId, item.Title, item.Description }))
				.ToListAsync(cancellationToken);

			bool outbound = !request.Direction.Equals("inbound", StringComparison.OrdinalIgnoreCase);
			bool inbound = !request.Direction.Equals("outbound", StringComparison.OrdinalIgnoreCase);
			List<GraphNode> nodes = [];
			List<GraphEdge> edges = [];
			Dictionary<Guid, string> profileSources = [];
			foreach (var row in profileRows.Where(row => seedProfileIds.Contains(row.Id)))
			{
				nodes.Add(this.ProfileNode(row.SourceKey, row.Id, row.Title, row.Description));
				profileSources.TryAdd(row.Id, row.SourceKey);
			}
			foreach (var row in childRows.Where(row => seedProfileIds.Contains(row.OwnerId)))
			{
				nodes.Add(this.ProfileNode(row.SourceKey, row.Id, row.Title, row.Description));
				string kind = row.SourceKey == DiscoverySourceKey ? "discovered" : "created";
				if (outbound && AllowsRelationship(request, kind))
				{
					edges.Add(this.ContainmentEdge(
						kind == "discovered" ? DiscovererSourceKey : CreatorSourceKey,
						row.OwnerId,
						row.SourceKey,
						row.Id,
						kind));
				}
			}
			foreach (var row in profileRows.Where(row => !seedProfileIds.Contains(row.Id)))
			{
				nodes.Add(this.ProfileNode(row.SourceKey, row.Id, row.Title, row.Description));
				profileSources.TryAdd(row.Id, row.SourceKey);
			}
			foreach (Influence row in influenceRows)
			{
				if (!AllowsRelationship(request, "historical-influence")
					|| !(seedProfileIds.Contains(row.InfluencerProfileId) || seedProfileIds.Contains(row.InfluencedProfileId))
					|| (!inbound && !seedProfileIds.Contains(row.InfluencerProfileId))
					|| (!outbound && !seedProfileIds.Contains(row.InfluencedProfileId)))
				{
					continue;
				}
				if (!profileSources.TryGetValue(row.InfluencerProfileId, out string? source)
					|| !profileSources.TryGetValue(row.InfluencedProfileId, out string? target))
				{
					continue;
				}
				edges.Add(new GraphEdge
				{
					LogicalId = $"influence:{row.Id}",
					Source = new GraphRecordReference(source, source, row.InfluencerProfileId.ToString()),
					Target = new GraphRecordReference(target, target, row.InfluencedProfileId.ToString()),
					RelationshipKind = "historical-influence",
					RelationshipTypeKey = DemosInfluenceRelationshipTypes.TypeKeyForInfluenceTypeId(row.InfluenceTypeId),
					Layer = GraphRelationshipLayer.Semantic,
					IsDirected = true,
					Assertions =
					[
						new GraphEdgeAssertion
						{
							ProviderKey = ProviderIdentityKey,
							RelationshipId = row.Id.ToString(),
							EvidenceKind = "historical-influence",
							EvidenceSummary = row.Description,
						},
					],
				});
			}

			// Neighbour counts come from the rows already read: no further query.
			Dictionary<Guid, HashSet<Guid>> neighbours = answerProfileIds.ToDictionary(id => id, _ => new HashSet<Guid>());
			foreach (var row in childRows)
			{
				string kind = row.SourceKey == DiscoverySourceKey ? "discovered" : "created";
				if (outbound && AllowsRelationship(request, kind) && neighbours.TryGetValue(row.OwnerId, out HashSet<Guid>? owned))
				{
					owned.Add(row.Id);
				}
			}
			if (AllowsRelationship(request, "historical-influence"))
			{
				foreach (Influence row in influenceRows)
				{
					if (outbound && neighbours.TryGetValue(row.InfluencerProfileId, out HashSet<Guid>? influenced))
					{
						influenced.Add(row.InfluencedProfileId);
					}
					if (inbound && neighbours.TryGetValue(row.InfluencedProfileId, out HashSet<Guid>? influencers))
					{
						influencers.Add(row.InfluencerProfileId);
					}
				}
			}
			Dictionary<Guid, int> neighbourCounts = neighbours.ToDictionary(pair => pair.Key, pair => pair.Value.Count(id => id != pair.Key));

			bool providerLimit = nodes.Count > request.MaxNodes || edges.Count > request.MaxEdges;
			return new GraphNeighbourhoodResult
			{
				Nodes = nodes
					.DistinctBy(node => $"{node.Reference.SourceKey}:{node.Reference.Id}")
					.Take(request.MaxNodes)
					.Select(node => node.Reference.EntityTypeKey is DiscovererSourceKey or CreatorSourceKey or BelieverSourceKey
						&& neighbourCounts.TryGetValue(Guid.Parse(node.Reference.Id), out int count)
						? WithNeighbourCount(node, count)
						: node)
					.ToArray(),
				Edges = edges
					.Take(request.MaxEdges)
					.ToArray(),
				Completeness = providerLimit ? "partial" : "complete",
				TruncationReasons = providerLimit ? ["provider-limit"] : Array.Empty<string>(),
				Message = providerLimit ? "The Demos graph provider applied the requested result limits." : null,
			};
		}

		/// <summary>
		/// Reads the caller's platform permission set once and checks the four this projection needs against it, rather
		/// than asking four times (each ask builds the whole set again in its own database scope).
		/// </summary>
		private async Task<bool> CanReadGraphAsync(CancellationToken cancellationToken)
		{
			IReadOnlySet<string> granted = await this.permissionEvaluation.GetEffectivePermissionsAsync(
				this.userContext.CurrentUserId,
				RoleScope.Platform,
				null,
				cancellationToken).ConfigureAwait(false);
			return granted.Contains(DemosPermissionConstants.DiscovererProfilesRead)
				&& granted.Contains(DemosPermissionConstants.CreatorProfilesRead)
				&& granted.Contains(DemosPermissionConstants.BelieverProfilesRead)
				&& granted.Contains(DemosPermissionConstants.InfluencesRead);
		}

		private static GraphNode WithNeighbourCount(GraphNode node, int count)
		{
			return new GraphNode
			{
				Reference = node.Reference,
				Title = node.Title,
				Description = node.Description,
				NeighbourCount = count,
			};
		}

		/// <inheritdoc />
		/// <remarks>
		/// Runs each query this provider uses once with no ids: the data model is built and the queries compiled, but no
		/// record is read, so no principal or permission is needed.
		/// </remarks>
		public async Task WarmUpAsync(CancellationToken cancellationToken = default)
		{
			Guid[] none = [];
			_ = await this.discoverers.Query().Where(item => none.Contains(item.Id)).ToListAsync(cancellationToken);
			_ = await this.creators.Query().Where(item => none.Contains(item.Id)).ToListAsync(cancellationToken);
			_ = await this.believers.Query().Where(item => none.Contains(item.Id)).ToListAsync(cancellationToken);
			_ = await this.discoveries.Query().Where(item => none.Contains(item.DiscovererProfileId)).ToListAsync(cancellationToken);
			_ = await this.creations.Query().Where(item => none.Contains(item.CreatorProfileId)).ToListAsync(cancellationToken);
			_ = await this.influences.Query()
				.Where(item => none.Contains(item.InfluencerProfileId) || none.Contains(item.InfluencedProfileId))
				.ToListAsync(cancellationToken);
		}

		private static bool AllowsRelationship(
			GraphNeighbourhoodRequest request,
			string relationshipKind)
		{
			return request.RelationshipKinds.Count == 0
				|| request.RelationshipKinds.Contains(relationshipKind, StringComparer.Ordinal);
		}

		private GraphNode ProfileNode(string sourceKey, Guid id, string title, string? description)
		{
			return new GraphNode
			{
				Reference = new GraphRecordReference(sourceKey, sourceKey, id.ToString()),
				Title = title,
				Description = description,
			};
		}

		private GraphEdge ContainmentEdge(
			string sourceKey,
			Guid sourceId,
			string targetKey,
			Guid targetId,
			string kind)
		{
			return new GraphEdge
			{
				LogicalId = $"{kind}:{sourceId}:{targetId}",
				Source = new GraphRecordReference(sourceKey, sourceKey, sourceId.ToString()),
				Target = new GraphRecordReference(targetKey, targetKey, targetId.ToString()),
				RelationshipKind = kind,
				Layer = GraphRelationshipLayer.Containment,
				IsDirected = true,
				Assertions =
				[
					new GraphEdgeAssertion
					{
						ProviderKey = ProviderIdentityKey,
						RelationshipId = $"{kind}:{sourceId}:{targetId}",
					},
				],
			};
		}
	}
}
