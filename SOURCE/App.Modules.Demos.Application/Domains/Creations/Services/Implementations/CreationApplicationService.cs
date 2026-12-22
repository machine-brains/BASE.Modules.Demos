using App.Modules.Demos.Application.Domains.Creations.Structures.InTransit.Dtos;
using App.Modules.Demos.Application.Domains.Creators.Services;
using App.Modules.Demos.Domain.Domains.Creations.Structures.AtRest.Models;
using App.Modules.Demos.Domain.Domains.Creators.Repositories;
using App.Modules.Demos.Application.Domains.Reputations.Models;
using App.Modules.Demos.Application.Domains.Reputations.Services;
using App.Modules.Sys.Application.Base;
using App.Modules.Sys.Infrastructure.Services;
using App.Modules.Sys.Shared.Domains.Diagnostics;

namespace App.Modules.Demos.Application.Domains.Creators.Services.Implementations
{
    /// <summary>
    /// CRUST application service for <see cref="Creation"/>.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Objective: a Creation belongs to a Reputation Profile, and writing one is also a statement about that person: the
    /// matching top tag goes onto the profile in the same all-or-nothing write (Reputation Profile plan, D7).
    /// </para>
    /// <para>
    /// Constellation: <c>controller -&gt; this -&gt; IReputationChildRules (profile exists, caller may edit it, top tag added)
    /// -&gt; repositories</c>, all inside one <see cref="IAtomicWriteService"/> call. Invariant: a Creation is never written for
    /// a profile that does not exist or that the caller may not edit, and never without its tag.
    /// </para>
    /// </remarks>
    public class CreationApplicationService
        : SimpleCrustStateAppServiceBase<Creation, CreationReadDto>,
          ICreationApplicationService
    {
        private readonly IReputationChildRules _childRules;
        private readonly IAtomicWriteService _atomicWrites;

        /// <summary>
        /// Initializes a new instance of the
        /// <see cref="CreationApplicationService"/> class.
        /// </summary>
        public CreationApplicationService(
            ICreationRepository repository,
            IReputationChildRules childRules,
            IAtomicWriteService atomicWrites,
            IObjectMappingService objectMappingService,
            IAppLogger loggingService)
            : base(repository, objectMappingService, loggingService)
        {
            this._childRules = childRules ?? throw new ArgumentNullException(nameof(childRules));
            this._atomicWrites = atomicWrites ?? throw new ArgumentNullException(nameof(atomicWrites));
        }

        /// <inheritdoc/>
        public override Task<CreationReadDto> CreateAsync(CreationReadDto dto, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(dto);
            return this._atomicWrites.ExecuteAsync(
                typeof(Creation),
                token => this.CreateCoreAsync(dto, token),
                cancellationToken);
        }

        /// <inheritdoc/>
        public override Task<CreationReadDto> UpdateAsync(Guid id, CreationReadDto dto, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(dto);
            return this._atomicWrites.ExecuteAsync(
                typeof(Creation),
                token => this.UpdateCoreAsync(id, dto, token),
                cancellationToken);
        }

        // A plain method, because a lambda handed to the atomic write cannot reach the base class's implementation directly.
        private Task<CreationReadDto> CreateCoreAsync(CreationReadDto dto, CancellationToken cancellationToken) => base.CreateAsync(dto, cancellationToken);

        private Task<CreationReadDto> UpdateCoreAsync(Guid id, CreationReadDto dto, CancellationToken cancellationToken) => base.UpdateAsync(id, dto, cancellationToken);

        /// <inheritdoc/>
        protected override async Task BeforeCreateAsync(Creation entity, CreationReadDto dto, CancellationToken cancellationToken)
        {
            await base.BeforeCreateAsync(entity, dto, cancellationToken).ConfigureAwait(false);
            await this._childRules.EnsureChildAllowedAsync(entity.ReputationProfileId, ReputationChildKind.Creation, cancellationToken).ConfigureAwait(false);
        }

        /// <inheritdoc/>
        protected override async Task BeforeUpdateAsync(Creation entity, CreationReadDto dto, CancellationToken cancellationToken)
        {
            await base.BeforeUpdateAsync(entity, dto, cancellationToken).ConfigureAwait(false);
            await this._childRules.EnsureChildAllowedAsync(entity.ReputationProfileId, ReputationChildKind.Creation, cancellationToken).ConfigureAwait(false);
        }

        /// <inheritdoc/>
        public IQueryable<CreationReadDto> QueryByProfile(Guid reputationProfileId)
        {
            return this.ObjectMappingService.ProjectTo<Creation, CreationReadDto>(
                this.Repository.Query().Where(e => e.ReputationProfileId == reputationProfileId));
        }
    }
}

