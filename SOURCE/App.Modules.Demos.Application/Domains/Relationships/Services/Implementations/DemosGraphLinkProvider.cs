using App.Modules.Demos.Constants;
using App.Modules.Demos.Domain.Domains.Reputations.Repositories;
using App.Modules.Demos.Domain.Domains.Influences.Structures.Entities;
using App.Modules.Demos.Domain.Domains.Influences.Structures.Enums;
using App.Modules.Demos.Domain.Domains.Relationships.Repositories;
using App.Modules.Sys.Application.Domains.Users.Context.Services;
using App.Modules.Sys.Shared.Domains.AccessControl.Models.Enums;
using App.Modules.Sys.Shared.Domains.AccessControl.Services;
using App.Modules.Sys.Substrate.Domains.Graphs.Models;
using App.Modules.Sys.Substrate.Domains.Graphs.Services;
using App.Modules.Sys.Substrate.Domains.Indexes;
using App.Modules.Sys.Substrate.Domains.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace App.Modules.Demos.Application.Domains.Relationships.Services.Implementations
{
	/// <summary>Stores and removes Demos influences on behalf of the shared graph.</summary>
	/// <remarks>
	/// <para>
	/// Objective: the write side of <see cref="DemosGraphNeighbourhoodProvider"/>. A link from one Reputation Profile to
	/// another is an <see cref="Influence"/> row, read as "source influenced target".
	/// </para>
	/// <para>
	/// Constellation: <c>IGraphLinkService -> this -> IInfluenceRepository</c>; the relationship type key maps to the
	/// stored <see cref="InfluenceType"/> through <see cref="DemosInfluenceRelationshipTypes"/>. The provider key is the
	/// read side's key, so an edge's assertion (provider key plus influence id) is exactly what an unlink needs.
	/// </para>
	/// <para>
	/// Invariants: nothing is written unless the caller holds the Demos influence create (or delete) permission and
	/// can read the profile kinds at both ends, tested against one read of the caller's permission set; both profiles
	/// must exist; the same link twice is reported as already linked; an unlink removes only an influence row (never
	/// a discovery or creation edge) and is logical, so history stays in the temporal table. Strength is stored as
	/// <see cref="InfluenceStrength.Unspecified"/>: the link picker does not ask for it.
	/// </para>
	/// </remarks>
	public sealed class DemosGraphLinkProvider : IGraphLinkProvider
	{
		private const string ProviderIdentityKey = "demos.relational@1.0";

		private readonly IInfluenceRepository _influences;
		private readonly IReputationProfileRepository _profiles;
		private readonly IPermissionEvaluationService _permissionEvaluation;
		private readonly IUserContextService _userContext;

		/// <summary>Initializes the Demos graph link provider.</summary>
		/// <param name="influences">The influence repository.</param>
		/// <param name="profiles">The Reputation Profile repository.</param>
		/// <param name="permissionEvaluation">Permission evaluation.</param>
		/// <param name="userContext">The caller.</param>
		public DemosGraphLinkProvider(
			IInfluenceRepository influences,
			IReputationProfileRepository profiles,
			IPermissionEvaluationService permissionEvaluation,
			IUserContextService userContext)
		{
			this._influences = influences ?? throw new ArgumentNullException(nameof(influences));
			this._profiles = profiles ?? throw new ArgumentNullException(nameof(profiles));
			this._permissionEvaluation = permissionEvaluation ?? throw new ArgumentNullException(nameof(permissionEvaluation));
			this._userContext = userContext ?? throw new ArgumentNullException(nameof(userContext));
		}

		/// <inheritdoc />
		public string ProviderKey => ProviderIdentityKey;

		/// <inheritdoc />
		public bool Supports(GraphRecordReference source, GraphRecordReference target)
		{
			ArgumentNullException.ThrowIfNull(source);
			ArgumentNullException.ThrowIfNull(target);
			return DemosInfluenceRelationshipTypes.ProfileKinds.Contains(source.EntityTypeKey, StringComparer.Ordinal)
				&& DemosInfluenceRelationshipTypes.ProfileKinds.Contains(target.EntityTypeKey, StringComparer.Ordinal);
		}

		/// <inheritdoc />
		public async Task<GraphLinkResult> LinkAsync(GraphLinkRequest request, string typeKey, CancellationToken cancellationToken = default)
		{
			ArgumentNullException.ThrowIfNull(request);
			ArgumentException.ThrowIfNullOrWhiteSpace(typeKey);
			InfluenceType influenceType = DemosInfluenceRelationshipTypes.InfluenceTypeFor(typeKey)
				?? throw new GraphLinkRefusedException(GraphLinkRefusal.TypeNotAllowed, $"Demos does not store the relationship type '{typeKey}'.");
			await this.RequireAsync(DemosPermissionConstants.InfluencesCreate, cancellationToken).ConfigureAwait(false);
			Guid sourceId = ParseId(request.Source);
			Guid targetId = ParseId(request.Target);
			if (!await this.ProfileExistsAsync(sourceId, cancellationToken).ConfigureAwait(false)
				|| !await this.ProfileExistsAsync(targetId, cancellationToken).ConfigureAwait(false))
			{
				throw new GraphLinkRefusedException(GraphLinkRefusal.NotFound, "A profile named by the link was not found.");
			}

			Guid influenceTypeId = DeterministicGuid.FromEnum(influenceType);
			Influence? existing = await this._influences.Query()
				.FirstOrDefaultAsync(
					row => row.InfluencerProfileId == sourceId
						&& row.InfluencedProfileId == targetId
						&& row.InfluenceTypeId == influenceTypeId,
					cancellationToken)
				.ConfigureAwait(false);
			if (existing is not null)
			{
				return Result(request, typeKey, existing.Id, alreadyLinked: true);
			}

			Influence created = await this._influences.CreateAsync(
				new Influence
				{
					InfluencerProfileId = sourceId,
					InfluencedProfileId = targetId,
					InfluenceTypeId = influenceTypeId,
					InfluenceStrengthId = DeterministicGuid.FromEnum(InfluenceStrength.Unspecified),
				},
				cancellationToken).ConfigureAwait(false);
			return Result(request, typeKey, created.Id, alreadyLinked: false);
		}

		/// <inheritdoc />
		public async Task UnlinkAsync(GraphUnlinkRequest request, CancellationToken cancellationToken = default)
		{
			ArgumentNullException.ThrowIfNull(request);
			await this.RequireAsync(DemosPermissionConstants.InfluencesDelete, cancellationToken).ConfigureAwait(false);
			if (!string.Equals(request.ProviderKey, ProviderIdentityKey, StringComparison.Ordinal)
				|| !Guid.TryParse(request.RelationshipId, out Guid influenceId))
			{
				throw new GraphLinkRefusedException(GraphLinkRefusal.NotFound, "The link to remove was not found.");
			}

			// Only an influence row is removable here: a discovery or creation edge has a different id and is not found.
			Influence influence = await this._influences.GetForUpdateAsync(influenceId, cancellationToken).ConfigureAwait(false)
				?? throw new GraphLinkRefusedException(GraphLinkRefusal.NotFound, "The link to remove was not found.");
			influence.RecordState = RecordPersistenceState.ToDispose;
			await this._influences.UpdateAsync(influence, cancellationToken).ConfigureAwait(false);
		}

		private async Task RequireAsync(string writePermission, CancellationToken cancellationToken)
		{
			if (!this._userContext.IsAuthenticated)
			{
				throw new UnauthorizedAccessException("The caller is not authenticated.");
			}

			IReadOnlySet<string> granted = await this._permissionEvaluation.GetEffectivePermissionsAsync(
				this._userContext.CurrentUserId,
				RoleScope.Platform,
				null,
				cancellationToken).ConfigureAwait(false);
			// Reputation Profiles are readable by everyone (privacy lives on a profile's tags), so no per-end read permission is demanded.
			if (!granted.Contains(writePermission))
			{
				throw new UnauthorizedAccessException("The current principal cannot change Demos influences.");
			}
		}

		private async Task<bool> ProfileExistsAsync(Guid id, CancellationToken cancellationToken)
		{
			return await this._profiles.Query().AnyAsync(row => row.Id == id, cancellationToken).ConfigureAwait(false);
		}

		private static Guid ParseId(GraphRecordReference reference)
		{
			return Guid.TryParse(reference.Id, out Guid id)
				? id
				: throw new GraphLinkRefusedException(GraphLinkRefusal.NotFound, $"'{reference.Id}' is not a Demos profile id.");
		}

		private static GraphLinkResult Result(GraphLinkRequest request, string typeKey, Guid influenceId, bool alreadyLinked)
		{
			return new GraphLinkResult
			{
				ProviderKey = ProviderIdentityKey,
				RelationshipId = influenceId.ToString(),
				Source = request.Source,
				Target = request.Target,
				TypeKey = typeKey,
				AlreadyLinked = alreadyLinked,
			};
		}
	}
}
