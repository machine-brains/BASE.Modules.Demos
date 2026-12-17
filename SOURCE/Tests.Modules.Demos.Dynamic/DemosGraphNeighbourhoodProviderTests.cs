using App.Modules.Sys.Substrate.Domains.RegisteredNames.Constants;
using System.Collections;
using System.Linq.Expressions;
using System.Reflection;
using App.Modules.Demos.Application.Domains.Relationships.Services.Implementations;
using App.Modules.Demos.Constants;
using App.Modules.Demos.Domain.Domains.Beliefs.Repositories;
using App.Modules.Demos.Domain.Domains.Creators.Repositories;
using App.Modules.Demos.Domain.Domains.Creations.Repositories;
using App.Modules.Demos.Domain.Domains.Creations.Structures.AtRest.Models;
using App.Modules.Demos.Domain.Domains.Discoverers.Repositories;
using App.Modules.Demos.Domain.Domains.Discoveries.Repositories;
using App.Modules.Demos.Domain.Domains.Discoverers.Structures.AtRest;
using App.Modules.Demos.Domain.Domains.Discoveries.Structures.AtRest.Entities;
using App.Modules.Demos.Domain.Domains.Influences.Structures.Entities;
using App.Modules.Demos.Domain.Domains.Relationships.Repositories;
using App.Modules.Demos.Domain.Domains.Beliefs.Models;
using App.Modules.Sys.Application.Domains.Users.Context.Services;
using App.Modules.Sys.Shared.Domains.AccessControl.Models.Enums;
using App.Modules.Sys.Shared.Domains.AccessControl.Services;
using App.Modules.Sys.Substrate.Domains.Graphs.Models;
using Microsoft.EntityFrameworkCore.Query;
using App.Modules.Demos.Domain.Domains.Influences.Structures.Enums;
using App.Modules.Sys.Substrate.Domains.Indexes;
using App.Modules.Sys.Substrate.Domains.Models.Enums;
using NSubstitute;

namespace Tests.Modules.Demos.Dynamic
{
	/// <summary>Proves Demos relational graph authorization and neighbour projection.</summary>
	public sealed class DemosGraphNeighbourhoodProviderTests
	{
		[Fact]
		public async Task RejectsUnauthenticatedGraphReadsBeforeRepositoryMaterialization()
		{
			DemosGraphNeighbourhoodProvider provider = CreateProvider(
				isAuthenticated: false,
				[new DiscovererProfile()]);

			await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
				provider.ReadAsync(Request(Guid.NewGuid())));
		}

		[Fact]
		public async Task ProjectsInfluenceNeighboursAcrossQualifiedProfileSources()
		{
			Guid seedId = Guid.NewGuid();
			Guid neighbourId = Guid.NewGuid();
			DiscovererProfile seed = new() { Id = seedId, Title = "Seed" };
			CreatorProfile neighbour = new() { Id = neighbourId, Title = "Neighbour" };
			Influence influence = new()
			{
				InfluencerProfileId = seedId,
				InfluencedProfileId = neighbourId,
			};
			DemosGraphNeighbourhoodProvider provider = CreateProvider(
				isAuthenticated: true,
				[seed],
				[neighbour],
				[influence]);

			GraphNeighbourhoodResult result = await provider.ReadAsync(Request(seedId));

			Assert.Contains(result.Nodes, node =>
				node.Reference.SourceKey == RegisteredNameConstants.DataSourcePrefix + "demos.creator-profile@1.0"
				&& node.Reference.Id == neighbourId.ToString());
			Assert.Contains(result.Edges, edge =>
				edge.RelationshipKind == "historical-influence"
				&& edge.Layer == GraphRelationshipLayer.Semantic
				&& edge.Source.Id == seedId.ToString()
				&& edge.Target.Id == neighbourId.ToString());
		}

		[Fact]
		public async Task CarriesTheInfluenceTypeOnEachInfluenceEdge()
		{
			Guid seedId = Guid.NewGuid();
			Guid neighbourId = Guid.NewGuid();
			Guid otherId = Guid.NewGuid();
			DemosGraphNeighbourhoodProvider provider = CreateProvider(
				isAuthenticated: true,
				[new DiscovererProfile { Id = seedId, Title = "Seed" }],
				[new CreatorProfile { Id = neighbourId, Title = "Neighbour" }, new CreatorProfile { Id = otherId, Title = "Other" }],
				[
					new Influence { Id = Guid.NewGuid(), InfluencerProfileId = seedId, InfluencedProfileId = neighbourId, InfluenceTypeId = DeterministicGuid.FromEnum(InfluenceType.Direct) },
					new Influence { Id = Guid.NewGuid(), InfluencerProfileId = seedId, InfluencedProfileId = otherId, InfluenceTypeId = DeterministicGuid.FromEnum(InfluenceType.Unspecified) },
				]);

			GraphNeighbourhoodResult result = await provider.ReadAsync(Request(seedId));

			Assert.Equal("direct-influence", Assert.Single(result.Edges, edge => edge.Target.Id == neighbourId.ToString()).RelationshipTypeKey);
			Assert.Equal(GraphRelationshipTypeKeys.Default, Assert.Single(result.Edges, edge => edge.Target.Id == otherId.ToString()).RelationshipTypeKey);
		}

		[Fact]
		public async Task CountsEveryProfileNeighbourWhetherOrNotItIsInTheAnswer()
		{
			Guid seedId = Guid.NewGuid();
			Guid neighbourId = Guid.NewGuid();
			Guid farId = Guid.NewGuid();
			DiscovererProfile seed = new() { Id = seedId, Title = "Seed" };
			CreatorProfile neighbour = new() { Id = neighbourId, Title = "Neighbour" };
			CreatorProfile far = new() { Id = farId, Title = "Far" };
			Influence[] influences =
			[
				new() { Id = Guid.NewGuid(), InfluencerProfileId = seedId, InfluencedProfileId = neighbourId },
				new() { Id = Guid.NewGuid(), InfluencerProfileId = neighbourId, InfluencedProfileId = farId },
			];
			DemosGraphNeighbourhoodProvider provider = CreateProvider(
				isAuthenticated: true,
				[seed],
				[neighbour, far],
				influences);

			GraphNeighbourhoodResult result = await provider.ReadAsync(Request(seedId));

			// The seed links to one; the neighbour links to two (the seed and one not in this answer).
			Assert.Equal(1, Assert.Single(result.Nodes, node => node.Reference.Id == seedId.ToString()).NeighbourCount);
			Assert.Equal(2, Assert.Single(result.Nodes, node => node.Reference.Id == neighbourId.ToString()).NeighbourCount);
			Assert.DoesNotContain(result.Nodes, node => node.Reference.Id == farId.ToString());
		}

		[Fact]
		public async Task WarmsUpWithoutAPrincipalAndReadsNothing()
		{
			DemosGraphNeighbourhoodProvider provider = CreateProvider(
				isAuthenticated: false,
				[new DiscovererProfile { Id = Guid.NewGuid(), Title = "Unread" }]);

			await provider.WarmUpAsync();
		}

		[Fact]
		public async Task ReadsThePermissionSetOnceAndRejectsAMissingPermission()
		{
			IPermissionEvaluationService permissions = Substitute.For<IPermissionEvaluationService>();
			Guid seedId = Guid.NewGuid();
			DemosGraphNeighbourhoodProvider provider = CreateProvider(
				isAuthenticated: true,
				[new DiscovererProfile { Id = seedId, Title = "Seed" }],
				granted: new HashSet<string>(AllGraphPermissions.Where(key => key != DemosPermissionConstants.InfluencesRead)),
				permissions: permissions);

			await Assert.ThrowsAsync<UnauthorizedAccessException>(() => provider.ReadAsync(Request(seedId)));
			await permissions.Received(1).GetEffectivePermissionsAsync(
				Arg.Any<Guid>(), RoleScope.Platform, null, Arg.Any<CancellationToken>());
			await permissions.DidNotReceiveWithAnyArgs().HasPermissionAsync(default, default!, default, default, default);
		}

		[Fact]
		public async Task DrawsOnlyTheSeedsDiscoveriesButCountsTheNeighbours()
		{
			Guid seedId = Guid.NewGuid();
			Guid neighbourId = Guid.NewGuid();
			Discovery seedFinding = new() { Id = Guid.NewGuid(), DiscovererProfileId = seedId, Title = "Seed finding" };
			Discovery neighbourFinding = new() { Id = Guid.NewGuid(), DiscovererProfileId = neighbourId, Title = "Neighbour finding" };
			DemosGraphNeighbourhoodProvider provider = CreateProvider(
				isAuthenticated: true,
				[new DiscovererProfile { Id = seedId, Title = "Seed" }, new DiscovererProfile { Id = neighbourId, Title = "Neighbour" }],
				influences: [new Influence { Id = Guid.NewGuid(), InfluencerProfileId = seedId, InfluencedProfileId = neighbourId }],
				discoveries: [seedFinding, neighbourFinding]);

			GraphNeighbourhoodResult result = await provider.ReadAsync(Request(seedId));

			Assert.Contains(result.Nodes, node => node.Reference.Id == seedFinding.Id.ToString());
			Assert.DoesNotContain(result.Nodes, node => node.Reference.Id == neighbourFinding.Id.ToString());
			Assert.Contains(result.Edges, edge => edge.RelationshipKind == "discovered" && edge.Target.Id == seedFinding.Id.ToString());
			// The seed: its finding and the neighbour. The neighbour: its finding and the seed.
			Assert.Equal(2, Assert.Single(result.Nodes, node => node.Reference.Id == seedId.ToString()).NeighbourCount);
			Assert.Equal(2, Assert.Single(result.Nodes, node => node.Reference.Id == neighbourId.ToString()).NeighbourCount);
		}

		[Fact]
		public async Task LinksTwoProfilesWithTheChosenTypeAsOneInfluence()
		{
			Guid sourceId = Guid.NewGuid();
			Guid targetId = Guid.NewGuid();
			LinkFixture fixture = new(profileIds: [sourceId, targetId]);

			GraphLinkResult result = await fixture.Provider.LinkAsync(
				LinkRequest(sourceId, targetId, "direct-influence"), "direct-influence");

			Assert.False(result.AlreadyLinked);
			Assert.Equal("direct-influence", result.TypeKey);
			Assert.Equal("demos.relational@1.0", result.ProviderKey);
			Influence created = Assert.Single(fixture.Created);
			Assert.Equal(sourceId, created.InfluencerProfileId);
			Assert.Equal(targetId, created.InfluencedProfileId);
			Assert.Equal(DeterministicGuid.FromEnum(InfluenceType.Direct), created.InfluenceTypeId);
			Assert.Equal(DeterministicGuid.FromEnum(InfluenceStrength.Unspecified), created.InfluenceStrengthId);
		}

		[Fact]
		public async Task StoresTheDefaultTypeAsAnUnspecifiedInfluence()
		{
			Guid sourceId = Guid.NewGuid();
			Guid targetId = Guid.NewGuid();
			LinkFixture fixture = new(profileIds: [sourceId, targetId]);

			await fixture.Provider.LinkAsync(LinkRequest(sourceId, targetId, null), GraphRelationshipTypeKeys.Default);

			Assert.Equal(DeterministicGuid.FromEnum(InfluenceType.Unspecified), Assert.Single(fixture.Created).InfluenceTypeId);
		}

		[Fact]
		public async Task ReportsAnExistingLinkAsAlreadyLinkedAndWritesNothing()
		{
			Guid sourceId = Guid.NewGuid();
			Guid targetId = Guid.NewGuid();
			Influence existing = new()
			{
				Id = Guid.NewGuid(),
				InfluencerProfileId = sourceId,
				InfluencedProfileId = targetId,
				InfluenceTypeId = DeterministicGuid.FromEnum(InfluenceType.Direct),
			};
			LinkFixture fixture = new(profileIds: [sourceId, targetId], existing: [existing]);

			GraphLinkResult result = await fixture.Provider.LinkAsync(
				LinkRequest(sourceId, targetId, "direct-influence"), "direct-influence");

			Assert.True(result.AlreadyLinked);
			Assert.Equal(existing.Id.ToString(), result.RelationshipId);
			Assert.Empty(fixture.Created);
		}

		[Fact]
		public async Task RefusesALinkWithoutTheCreatePermissionOrAReadPermissionForAnEnd()
		{
			Guid sourceId = Guid.NewGuid();
			Guid targetId = Guid.NewGuid();
			LinkFixture noCreate = new(
				profileIds: [sourceId, targetId],
				granted: new HashSet<string>(AllGraphPermissions));
			LinkFixture noRead = new(
				profileIds: [sourceId, targetId],
				granted: new HashSet<string> { DemosPermissionConstants.InfluencesCreate });

			await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
				noCreate.Provider.LinkAsync(LinkRequest(sourceId, targetId, null), GraphRelationshipTypeKeys.Default));
			await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
				noRead.Provider.LinkAsync(LinkRequest(sourceId, targetId, null), GraphRelationshipTypeKeys.Default));
			Assert.Empty(noCreate.Created);
			Assert.Empty(noRead.Created);
		}

		[Fact]
		public async Task RefusesALinkWhenAProfileDoesNotExist()
		{
			Guid sourceId = Guid.NewGuid();
			LinkFixture fixture = new(profileIds: [sourceId]);

			GraphLinkRefusedException refused = await Assert.ThrowsAsync<GraphLinkRefusedException>(() =>
				fixture.Provider.LinkAsync(LinkRequest(sourceId, Guid.NewGuid(), null), GraphRelationshipTypeKeys.Default));

			Assert.Equal(GraphLinkRefusal.NotFound, refused.Refusal);
			Assert.Empty(fixture.Created);
		}

		[Fact]
		public async Task RefusesATypeDemosDoesNotStore()
		{
			Guid sourceId = Guid.NewGuid();
			Guid targetId = Guid.NewGuid();
			LinkFixture fixture = new(profileIds: [sourceId, targetId]);

			GraphLinkRefusedException refused = await Assert.ThrowsAsync<GraphLinkRefusedException>(() =>
				fixture.Provider.LinkAsync(LinkRequest(sourceId, targetId, "daughter-of"), "daughter-of"));

			Assert.Equal(GraphLinkRefusal.TypeNotAllowed, refused.Refusal);
		}

		[Fact]
		public async Task UnlinksAnInfluenceLogicallyAndRefusesWithoutTheDeletePermission()
		{
			Influence influence = new() { Id = Guid.NewGuid() };
			LinkFixture allowed = new(profileIds: [], tracked: influence);
			LinkFixture denied = new(
				profileIds: [],
				granted: new HashSet<string>(AllGraphPermissions) { DemosPermissionConstants.InfluencesCreate },
				tracked: influence);

			await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
				denied.Provider.UnlinkAsync(Unlink(influence.Id.ToString())));
			await allowed.Provider.UnlinkAsync(Unlink(influence.Id.ToString()));

			Assert.Equal(RecordPersistenceState.ToDispose, influence.RecordState);
		}

		[Fact]
		public async Task RefusesToUnlinkWhatIsNotAnInfluence()
		{
			LinkFixture fixture = new(profileIds: []);

			GraphLinkRefusedException notGuid = await Assert.ThrowsAsync<GraphLinkRefusedException>(() =>
				fixture.Provider.UnlinkAsync(Unlink("discovered:not-a-guid")));
			GraphLinkRefusedException unknown = await Assert.ThrowsAsync<GraphLinkRefusedException>(() =>
				fixture.Provider.UnlinkAsync(Unlink(Guid.NewGuid().ToString())));

			Assert.Equal(GraphLinkRefusal.NotFound, notGuid.Refusal);
			Assert.Equal(GraphLinkRefusal.NotFound, unknown.Refusal);
		}

		[Fact]
		public void DeclaresEveryStoredTypeBetweenTheThreeProfileKindsAndMapsItBack()
		{
			DemosGraphRelationshipTypeDeclarationSource source = new();

			Assert.Equal(DemosInfluenceRelationshipTypes.Entries.Count, source.Declarations.Count);
			Assert.All(source.Declarations, declaration => Assert.Equal(9, declaration.Pairs.Count));
			Assert.All(DemosInfluenceRelationshipTypes.Entries, entry =>
				Assert.Equal(entry.Declaration.Key, DemosInfluenceRelationshipTypes.TypeKeyFor(entry.InfluenceType)));
			Assert.Equal(InfluenceType.Unspecified, DemosInfluenceRelationshipTypes.InfluenceTypeFor(GraphRelationshipTypeKeys.Default));
			Assert.Null(DemosInfluenceRelationshipTypes.InfluenceTypeFor("daughter-of"));
		}

		private static GraphLinkRequest LinkRequest(Guid sourceId, Guid targetId, string? typeKey)
		{
			return new GraphLinkRequest
			{
				Source = new GraphRecordReference(RegisteredNameConstants.DataSourcePrefix + "demos.discoverer-profile@1.0", RegisteredNameConstants.RecordTypePrefix + "demos.discoverer-profile@1.0", sourceId.ToString()),
				Target = new GraphRecordReference(RegisteredNameConstants.DataSourcePrefix + "demos.discoverer-profile@1.0", RegisteredNameConstants.RecordTypePrefix + "demos.discoverer-profile@1.0", targetId.ToString()),
				TypeKey = typeKey,
			};
		}

		private static GraphUnlinkRequest Unlink(string relationshipId)
		{
			return new GraphUnlinkRequest { ProviderKey = "demos.relational@1.0", RelationshipId = relationshipId };
		}

		private sealed class LinkFixture
		{
			public LinkFixture(
				IReadOnlyList<Guid> profileIds,
				IReadOnlyList<Influence>? existing = null,
				IReadOnlySet<string>? granted = null,
				Influence? tracked = null)
			{
				IInfluenceRepository influences = Substitute.For<IInfluenceRepository>();
				influences.Query().Returns(new TestAsyncQueryable<Influence>(existing ?? []));
				influences.CreateAsync(Arg.Any<Influence>(), Arg.Any<CancellationToken>())
					.Returns(call =>
					{
						Influence row = call.Arg<Influence>()!;
						row.Id = Guid.NewGuid();
						this.Created.Add(row);
						return Task.FromResult(row);
					});
				influences.GetForUpdateAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>())
					.Returns(call => Task.FromResult(tracked is not null && tracked.Id == call.Arg<Guid>() ? tracked : null));
				IDiscovererProfileRepository discoverers = Substitute.For<IDiscovererProfileRepository>();
				discoverers.Query().Returns(new TestAsyncQueryable<DiscovererProfile>(
					profileIds.Select(id => new DiscovererProfile { Id = id }).ToArray()));
				IPermissionEvaluationService permissions = Substitute.For<IPermissionEvaluationService>();
				permissions.GetEffectivePermissionsAsync(
						Arg.Any<Guid>(), Arg.Any<RoleScope>(), Arg.Any<Guid?>(), Arg.Any<CancellationToken>())
					.Returns(granted ?? new HashSet<string>(AllGraphPermissions)
					{
						DemosPermissionConstants.InfluencesCreate,
						DemosPermissionConstants.InfluencesDelete,
					});
				IUserContextService userContext = Substitute.For<IUserContextService>();
				userContext.IsAuthenticated.Returns(true);
				userContext.CurrentUserId.Returns(Guid.NewGuid());
				this.Provider = new DemosGraphLinkProvider(
					influences,
					discoverers,
					Substitute.For<ICreatorProfileRepository>(),
					Substitute.For<IBelieverProfileRepository>(),
					permissions,
					userContext);
			}

			public DemosGraphLinkProvider Provider { get; }

			public List<Influence> Created { get; } = [];
		}

		private static readonly IReadOnlySet<string> AllGraphPermissions = new HashSet<string>
		{
			DemosPermissionConstants.DiscovererProfilesRead,
			DemosPermissionConstants.CreatorProfilesRead,
			DemosPermissionConstants.BelieverProfilesRead,
			DemosPermissionConstants.InfluencesRead,
		};

		private static DemosGraphNeighbourhoodProvider CreateProvider(
			bool isAuthenticated,
			IReadOnlyList<DiscovererProfile> discoverers,
			IReadOnlyList<CreatorProfile>? creators = null,
			IReadOnlyList<Influence>? influences = null,
			IReadOnlyList<Discovery>? discoveries = null,
			IReadOnlySet<string>? granted = null,
			IPermissionEvaluationService? permissions = null)
		{
			IDiscovererProfileRepository discovererRepository =
				Substitute.For<IDiscovererProfileRepository>();
			discovererRepository.Query().Returns(new TestAsyncQueryable<DiscovererProfile>(discoverers));
			ICreatorProfileRepository creatorRepository =
				Substitute.For<ICreatorProfileRepository>();
			creatorRepository.Query().Returns(new TestAsyncQueryable<CreatorProfile>(creators ?? []));
			IBelieverProfileRepository believerRepository =
				Substitute.For<IBelieverProfileRepository>();
			believerRepository.Query().Returns(new TestAsyncQueryable<BelieverProfile>([]));
			IDiscoveryRepository discoveryRepository = Substitute.For<IDiscoveryRepository>();
			discoveryRepository.Query().Returns(new TestAsyncQueryable<Discovery>(discoveries ?? []));
			ICreationRepository creationRepository = Substitute.For<ICreationRepository>();
			creationRepository.Query().Returns(new TestAsyncQueryable<Creation>([]));
			IInfluenceRepository influenceRepository = Substitute.For<IInfluenceRepository>();
			influenceRepository.Query().Returns(new TestAsyncQueryable<Influence>(influences ?? []));
			IPermissionEvaluationService permissionEvaluation =
				permissions ?? Substitute.For<IPermissionEvaluationService>();
			permissionEvaluation.GetEffectivePermissionsAsync(
					Arg.Any<Guid>(),
					Arg.Any<RoleScope>(),
					Arg.Any<Guid?>(),
					Arg.Any<CancellationToken>())
				.Returns(granted ?? AllGraphPermissions);
			IUserContextService userContext = Substitute.For<IUserContextService>();
			userContext.IsAuthenticated.Returns(isAuthenticated);
			userContext.CurrentUserId.Returns(Guid.NewGuid());

			return new DemosGraphNeighbourhoodProvider(
				discovererRepository,
				creatorRepository,
				believerRepository,
				discoveryRepository,
				creationRepository,
				influenceRepository,
				permissionEvaluation,
				userContext);
		}

		private static GraphNeighbourhoodRequest Request(Guid seedId)
		{
			return new GraphNeighbourhoodRequest
			{
				Seeds =
				[
					new GraphRecordReference(RegisteredNameConstants.DataSourcePrefix + "demos.discoverer-profile@1.0", RegisteredNameConstants.RecordTypePrefix + "demos.discoverer-profile@1.0", seedId.ToString())
				],
				Direction = "both",
				MaxDepth = 2,
				MaxNodes = 20,
				MaxEdges = 20,
				MaxExecutionMilliseconds = 1000,
			};
		}

		private sealed class TestAsyncQueryable<T> : IOrderedQueryable<T>, IAsyncEnumerable<T>
		{
			private readonly IQueryable<T> inner;

			public TestAsyncQueryable(IEnumerable<T> source)
			{
				this.inner = source.AsQueryable();
			}

			private TestAsyncQueryable(IQueryable<T> inner)
			{
				this.inner = inner;
			}

			public Type ElementType => this.inner.ElementType;
			public Expression Expression => this.inner.Expression;
			public IQueryProvider Provider => new AsyncProvider(this.inner.Provider);
			public IEnumerator<T> GetEnumerator() => this.inner.GetEnumerator();
			IEnumerator IEnumerable.GetEnumerator() => this.inner.GetEnumerator();

			public IAsyncEnumerator<T> GetAsyncEnumerator(
				CancellationToken cancellationToken = default)
			{
				return new AsyncEnumerator(this.inner.GetEnumerator());
			}

			private sealed class AsyncProvider : IQueryProvider, IAsyncQueryProvider
			{
				private readonly IQueryProvider inner;

				public AsyncProvider(IQueryProvider inner)
				{
					this.inner = inner;
				}

				public IQueryable CreateQuery(Expression expression)
				{
					Type elementType = expression.Type.GetGenericArguments()[0];
					return (IQueryable)Activator.CreateInstance(
						typeof(TestAsyncQueryable<>).MakeGenericType(elementType),
						BindingFlags.Instance | BindingFlags.NonPublic,
						null,
						[this.inner.CreateQuery(expression)],
						null)!;
				}

				public IQueryable<TElement> CreateQuery<TElement>(Expression expression)
				{
					return new TestAsyncQueryable<TElement>(this.inner.CreateQuery<TElement>(expression));
				}

				public object? Execute(Expression expression) => this.inner.Execute(expression);
				public TResult Execute<TResult>(Expression expression) => this.inner.Execute<TResult>(expression);

				public TResult ExecuteAsync<TResult>(
					Expression expression,
					CancellationToken cancellationToken = default)
				{
					Type resultType = typeof(TResult);
					if (resultType.IsGenericType
						&& resultType.GetGenericTypeDefinition() == typeof(Task<>))
					{
						Type elementType = resultType.GetGenericArguments()[0];
						object? result = this.inner.Execute(expression);
						return (TResult)typeof(Task).GetMethod(nameof(Task.FromResult))!
							.MakeGenericMethod(elementType)
							.Invoke(null, [result])!;
					}

					return this.inner.Execute<TResult>(expression);
				}
			}

			private sealed class AsyncEnumerator : IAsyncEnumerator<T>
			{
				private readonly IEnumerator<T> inner;

				public AsyncEnumerator(IEnumerator<T> inner)
				{
					this.inner = inner;
				}

				public T Current => this.inner.Current;
				public ValueTask<bool> MoveNextAsync() => ValueTask.FromResult(this.inner.MoveNext());
				public ValueTask DisposeAsync()
				{
					this.inner.Dispose();
					return ValueTask.CompletedTask;
				}
			}
		}
	}
}
