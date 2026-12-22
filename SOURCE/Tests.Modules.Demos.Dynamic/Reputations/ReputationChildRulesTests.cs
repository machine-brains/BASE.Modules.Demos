using App.Modules.Demos.Application.Domains.Creations.Structures.InTransit.Dtos;
using App.Modules.Demos.Application.Domains.Creators.Services.Implementations;
using App.Modules.Demos.Application.Domains.Reputations.Models;
using App.Modules.Demos.Application.Domains.Reputations.Services.Implementations;
using App.Modules.Demos.Domain.Domains.Contributions.Structures.AtRest.Entities;
using App.Modules.Demos.Domain.Domains.Creations.Structures.AtRest.Models;
using App.Modules.Demos.Domain.Domains.Reputations.Structures.AtRest.Entities.Implementations;
using App.Modules.Sys.Domains.Exceptions;
using App.Modules.Sys.Shared.Domains.Diagnostics;
using App.Modules.Sys.Substrate.Domains.Models.Enums;
using NSubstitute;

namespace Tests.Modules.Demos.Dynamic.Reputations
{
    /// <summary>
    /// The rules that tie a profile's children to its top tags: a child adds its top tag, a top tag stays while a child
    /// exists, and a child is written only for a profile that exists and that the caller may edit.
    /// </summary>
    /// <remarks>
    /// Objective: prove Plan 2 decision D7 over the in-memory world. The world's Creators and Seekers tags carry the seeded
    /// stable keys, so the rules find them exactly as they will in the database. Profile One belongs to the signed-in owner
    /// and already carries Creators; it does not carry Seekers.
    /// </remarks>
    public sealed class ReputationChildRulesTests
    {
        [Fact]
        public async Task AContributionPutsTheSeekersTagOnTheProfileUnpublished()
        {
            ReputationWorld world = new ReputationWorld().AsOwnerOfProfileOne();
            world.AssignmentRepository.CreateAsync(Arg.Any<ReputationProfileTag>(), Arg.Any<CancellationToken>())
                .Returns(call => Task.FromResult(call.Arg<ReputationProfileTag>()));

            await world.ChildRules().EnsureChildAllowedAsync(ReputationWorld.ProfileOneId, ReputationChildKind.Contribution, TestContext.Current.CancellationToken);

            await world.AssignmentRepository.Received(1).CreateAsync(
                Arg.Is<ReputationProfileTag>(join => join.ReputationTagFK == ReputationWorld.SeekersId
                    && join.ReputationProfileFK == ReputationWorld.ProfileOneId
                    && !join.IsPublished),
                Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task ACreationOnAProfileThatAlreadyCarriesCreatorsAddsNothing()
        {
            ReputationWorld world = new ReputationWorld().AsOwnerOfProfileOne();
            ReputationProfileTag existing = world.Assignments.Single(join => join.ReputationProfileFK == ReputationWorld.ProfileOneId && join.ReputationTagFK == ReputationWorld.CreatorsId);
            existing.RecordState = RecordPersistenceState.Active;
            world.AssignmentRepository.FindByPairIncludingArchivedAsync(ReputationWorld.ProfileOneId, ReputationWorld.CreatorsId, Arg.Any<CancellationToken>())
                .Returns(existing);

            await world.ChildRules().EnsureChildAllowedAsync(ReputationWorld.ProfileOneId, ReputationChildKind.Creation, TestContext.Current.CancellationToken);

            await world.AssignmentRepository.DidNotReceive().CreateAsync(Arg.Any<ReputationProfileTag>(), Arg.Any<CancellationToken>());
            await world.AssignmentRepository.DidNotReceive().TransitionRecordStateAsync(Arg.Any<Guid>(), Arg.Any<string>(), Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task ATopTagRemovedEarlierIsRestoredNotDuplicated()
        {
            ReputationWorld world = new ReputationWorld().AsOwnerOfProfileOne();
            ReputationProfileTag archived = new()
            {
                Id = Guid.NewGuid(),
                ReputationProfileFK = ReputationWorld.ProfileOneId,
                ReputationTagFK = ReputationWorld.SeekersId,
                RecordState = RecordPersistenceState.Archived,
            };
            world.AssignmentRepository.FindByPairIncludingArchivedAsync(ReputationWorld.ProfileOneId, ReputationWorld.SeekersId, Arg.Any<CancellationToken>())
                .Returns(archived);

            await world.ChildRules().EnsureChildAllowedAsync(ReputationWorld.ProfileOneId, ReputationChildKind.Contribution, TestContext.Current.CancellationToken);

            await world.AssignmentRepository.Received(1).TransitionRecordStateAsync(archived.Id, "Active", Arg.Any<CancellationToken>());
            await world.AssignmentRepository.DidNotReceive().CreateAsync(Arg.Any<ReputationProfileTag>(), Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task AChildOfAProfileThatDoesNotExistIsRefused()
        {
            ReputationWorld world = new ReputationWorld().AsOwnerOfProfileOne();

            await Assert.ThrowsAsync<ResourceNotFoundException>(() => world.ChildRules().EnsureChildAllowedAsync(
                Guid.NewGuid(), ReputationChildKind.Creation, TestContext.Current.CancellationToken));
        }

        [Fact]
        public async Task AChildOfAProfileTheCallerMayNotEditIsRefused()
        {
            ReputationWorld world = new ReputationWorld().AsUnrelatedPersona();

            await Assert.ThrowsAsync<AuthorizationDeniedException>(() => world.ChildRules().EnsureChildAllowedAsync(
                ReputationWorld.ProfileOneId, ReputationChildKind.Creation, TestContext.Current.CancellationToken));
        }

        [Fact]
        public async Task ASignedOutCallerCannotAddAChild()
        {
            ReputationWorld world = new();

            await Assert.ThrowsAsync<AuthenticationRequiredException>(() => world.ChildRules().EnsureChildAllowedAsync(
                ReputationWorld.ProfileOneId, ReputationChildKind.Creation, TestContext.Current.CancellationToken));
        }

        [Fact]
        public async Task ATopTagCannotBeRemovedWhileAChildOfItsKindExists()
        {
            ReputationWorld world = new ReputationWorld().AsOwnerOfProfileOne();
            world.Creations.Add(new Creation { Id = Guid.NewGuid(), ReputationProfileId = ReputationWorld.ProfileOneId, Title = "A work" });

            await Assert.ThrowsAsync<ApplicationValidationException>(() => world.ChildRules().DemandTopTagsRemovableAsync(
                ReputationWorld.ProfileOneId, new[] { ReputationWorld.CreatorsId }, TestContext.Current.CancellationToken));
        }

        [Fact]
        public async Task ATopTagMayBeRemovedOnceNoChildOfItsKindRemains()
        {
            ReputationWorld world = new ReputationWorld().AsOwnerOfProfileOne();
            world.Creations.Add(new Creation { Id = Guid.NewGuid(), ReputationProfileId = ReputationWorld.ProfileTwoId, Title = "Someone else's work" });

            await world.ChildRules().DemandTopTagsRemovableAsync(
                ReputationWorld.ProfileOneId, new[] { ReputationWorld.CreatorsId }, TestContext.Current.CancellationToken);
        }

        [Fact]
        public async Task ASubTagIsNotProtectedByAChild()
        {
            ReputationWorld world = new ReputationWorld().AsOwnerOfProfileOne();
            world.Contributions.Add(new Contribution { Id = Guid.NewGuid(), ReputationProfileId = ReputationWorld.ProfileOneId, Title = "A teaching" });

            // Believers sits under Seekers; only the top tag itself is held in place.
            await world.ChildRules().DemandTopTagsRemovableAsync(
                ReputationWorld.ProfileOneId, new[] { ReputationWorld.BelieversId }, TestContext.Current.CancellationToken);
        }

        [Fact]
        public async Task TheCreationServiceWritesNothingForAProfileTheCallerMayNotEdit()
        {
            ReputationWorld world = new ReputationWorld().AsUnrelatedPersona();
            CreationReadDto dto = new() { ReputationProfileId = ReputationWorld.ProfileOneId, Title = "A work" };
            world.Mapper.Map<CreationReadDto, Creation>(Arg.Any<CreationReadDto>())
                .Returns(call => new Creation { ReputationProfileId = call.Arg<CreationReadDto>().ReputationProfileId, Title = call.Arg<CreationReadDto>().Title });
            CreationApplicationService service = new(
                world.CreationRepository,
                world.ChildRules(),
                new PassThroughAtomicWriteService(),
                world.Mapper,
                Substitute.For<IAppLogger>());

            await Assert.ThrowsAsync<AuthorizationDeniedException>(() => service.CreateAsync(dto, TestContext.Current.CancellationToken));

            await world.CreationRepository.DidNotReceive().CreateAsync(Arg.Any<Creation>(), Arg.Any<CancellationToken>());
            await world.AssignmentRepository.DidNotReceive().CreateAsync(Arg.Any<ReputationProfileTag>(), Arg.Any<CancellationToken>());
        }
    }
}
