using App.Modules.Demos.Application.Domains.Reputations.Services.Implementations;
using App.Modules.Demos.Application.Domains.Reputations.Structures.InTransit.Dtos;
using App.Modules.Demos.Domain.Domains.Reputations.Structures.AtRest.Entities.Implementations;
using App.Modules.Sys.Domains.Exceptions;
using App.Modules.Sys.Shared.Domains.Diagnostics;
using App.Modules.Sys.Substrate.Domains.Models.Enums;
using NSubstitute;

namespace Tests.Modules.Demos.Dynamic.Reputations
{
    /// <summary>The profile-and-tag join: one row per pair, ends must exist, only an editor writes, an end never moves.</summary>
    /// <remarks>
    /// Objective: the join rules the Template join has, plus the Reputation write rule. The database's unique pair index is
    /// the final guard; the service refuses the duplicate first and says why, so the client can show it under the picker.
    /// </remarks>
    public sealed class ReputationProfileTagApplicationServiceTests
    {
        private static ReputationProfileTagApplicationService Service(ReputationWorld world) =>
            new(
                world.AssignmentRepository,
                world.ProfileRepository,
                world.Policy(),
                world.ChildRules(),
                world.Mapper,
                Substitute.For<IAppLogger>());

        private static ReputationWorld Owner()
        {
            ReputationWorld world = new ReputationWorld().AsOwnerOfProfileOne();
            world.Mapper.Map<ReputationProfileTagWriteDto, ReputationProfileTag>(Arg.Any<ReputationProfileTagWriteDto>())
                .Returns(call => new ReputationProfileTag
                {
                    ReputationProfileFK = call.Arg<ReputationProfileTagWriteDto>().ReputationProfileFK,
                    ReputationTagFK = call.Arg<ReputationProfileTagWriteDto>().ReputationTagFK,
                    IsPublished = call.Arg<ReputationProfileTagWriteDto>().IsPublished,
                });
            world.AssignmentRepository.CreateAsync(Arg.Any<ReputationProfileTag>(), Arg.Any<CancellationToken>())
                .Returns(call => Task.FromResult(call.Arg<ReputationProfileTag>()));
            world.Mapper.ProjectTo<ReputationProfileTag, ReputationProfileTagReadDto>(Arg.Any<IQueryable<ReputationProfileTag>>())
                .Returns(call => call.Arg<IQueryable<ReputationProfileTag>>().Select(join => new ReputationProfileTagReadDto { Id = join.Id }));
            world.Mapper.Map<ReputationProfileTag, ReputationProfileTagReadDto>(Arg.Any<ReputationProfileTag>())
                .Returns(call => new ReputationProfileTagReadDto { Id = call.Arg<ReputationProfileTag>().Id });
            return world;
        }

        [Fact]
        public async Task ANewPairIsPersisted()
        {
            ReputationWorld world = Owner();

            await Service(world).CreateAsync(
                new ReputationProfileTagWriteDto { ReputationProfileFK = ReputationWorld.ProfileOneId, ReputationTagFK = ReputationWorld.SeekersExtraId },
                TestContext.Current.CancellationToken);

            await world.AssignmentRepository.Received(1).CreateAsync(
                Arg.Is<ReputationProfileTag>(join => join.ReputationTagFK == ReputationWorld.SeekersExtraId && join.Id != Guid.Empty),
                Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task APairThatAlreadyExistsIsRefused()
        {
            ReputationWorld world = Owner();
            world.AssignmentRepository.FindByPairIncludingArchivedAsync(ReputationWorld.ProfileOneId, ReputationWorld.CreatorsId, Arg.Any<CancellationToken>())
                .Returns(new ReputationProfileTag { Id = Guid.NewGuid(), RecordState = RecordPersistenceState.Active });

            ApplicationValidationException refused = await Assert.ThrowsAsync<ApplicationValidationException>(() => Service(world).CreateAsync(
                new ReputationProfileTagWriteDto { ReputationProfileFK = ReputationWorld.ProfileOneId, ReputationTagFK = ReputationWorld.CreatorsId },
                TestContext.Current.CancellationToken));

            Assert.Contains("already carries", string.Join(" ", refused.Errors.Values.SelectMany(messages => messages)));
            await world.AssignmentRepository.DidNotReceive().CreateAsync(Arg.Any<ReputationProfileTag>(), Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task AnArchivedPairSaysToRestoreItInsteadOfAddingAgain()
        {
            ReputationWorld world = Owner();
            world.AssignmentRepository.FindByPairIncludingArchivedAsync(ReputationWorld.ProfileOneId, ReputationWorld.SeekersExtraId, Arg.Any<CancellationToken>())
                .Returns(new ReputationProfileTag { Id = Guid.NewGuid(), RecordState = RecordPersistenceState.Archived });

            ApplicationValidationException refused = await Assert.ThrowsAsync<ApplicationValidationException>(() => Service(world).CreateAsync(
                new ReputationProfileTagWriteDto { ReputationProfileFK = ReputationWorld.ProfileOneId, ReputationTagFK = ReputationWorld.SeekersExtraId },
                TestContext.Current.CancellationToken));

            Assert.Contains("Restore", string.Join(" ", refused.Errors.Values.SelectMany(messages => messages)));
        }

        [Fact]
        public async Task BothEndsMustExist()
        {
            ReputationWorld world = Owner();

            await Assert.ThrowsAsync<ApplicationValidationException>(() => Service(world).CreateAsync(
                new ReputationProfileTagWriteDto { ReputationProfileFK = ReputationWorld.ProfileOneId, ReputationTagFK = Guid.NewGuid() },
                TestContext.Current.CancellationToken));
        }

        [Fact]
        public async Task OnlyAnEditorOfTheProfileMayTagIt()
        {
            ReputationWorld world = Owner();

            await Assert.ThrowsAsync<AuthorizationDeniedException>(() => Service(world).CreateAsync(
                new ReputationProfileTagWriteDto { ReputationProfileFK = ReputationWorld.ProfileThreeId, ReputationTagFK = ReputationWorld.CreatorsId },
                TestContext.Current.CancellationToken));
        }

        [Fact]
        public void TheJoinListShowsOnlyTheAssignmentsTheCallerMaySee()
        {
            ReputationWorld world = new();
            world.Mapper.ProjectTo<ReputationProfileTag, ReputationProfileTagReadDto>(Arg.Any<IQueryable<ReputationProfileTag>>())
                .Returns(call => call.Arg<IQueryable<ReputationProfileTag>>().Select(join => new ReputationProfileTagReadDto { Id = join.Id, ReputationTagFK = join.ReputationTagFK }));

            ReputationProfileTagReadDto[] visible = Service(world).Query().ToArray();

            // A signed-out caller sees Creators on profile One, the published Believers on profile Two and the public
            // Seekers extra on profile Three; the two unpublished Believers joins stay hidden.
            Assert.Equal(3, visible.Length);
            Assert.DoesNotContain(visible, join => join.Id == world.Assignments[1].Id);
            Assert.DoesNotContain(visible, join => join.Id == world.Assignments[3].Id);
        }

        [Fact]
        public async Task AnUpdateCannotMoveTheJoinToAnotherTag()
        {
            ReputationWorld world = Owner();
            ReputationProfileTag stored = world.Assignments[0];
            ReputationProfileTag tracked = new() { Id = stored.Id, ReputationProfileFK = stored.ReputationProfileFK, ReputationTagFK = stored.ReputationTagFK };
            world.AssignmentRepository.GetForUpdateAsync(stored.Id, Arg.Any<CancellationToken>()).Returns(tracked);
            world.Mapper.Map<ReputationProfileTagWriteDto, ReputationProfileTag>(Arg.Any<ReputationProfileTagWriteDto>(), Arg.Any<ReputationProfileTag>())
                .Returns(call =>
                {
                    ReputationProfileTag target = call.Arg<ReputationProfileTag>();
                    target.ReputationTagFK = call.Arg<ReputationProfileTagWriteDto>().ReputationTagFK;
                    return target;
                });

            await Assert.ThrowsAsync<ApplicationValidationException>(() => Service(world).UpdateAsync(
                stored.Id,
                new ReputationProfileTagWriteDto { Id = stored.Id, ReputationProfileFK = stored.ReputationProfileFK, ReputationTagFK = ReputationWorld.SeekersExtraId },
                TestContext.Current.CancellationToken));
        }

        [Fact]
        public async Task AnUpdateThatSendsNoEndsKeepsTheStoredOnesAndSavesTheSwitch()
        {
            ReputationWorld world = Owner();
            ReputationProfileTag stored = world.Assignments[0];
            ReputationProfileTag tracked = new() { Id = stored.Id, ReputationProfileFK = stored.ReputationProfileFK, ReputationTagFK = stored.ReputationTagFK };
            world.AssignmentRepository.GetForUpdateAsync(stored.Id, Arg.Any<CancellationToken>()).Returns(tracked);
            world.AssignmentRepository.UpdateAsync(Arg.Any<ReputationProfileTag>(), Arg.Any<CancellationToken>())
                .Returns(call => Task.FromResult(call.Arg<ReputationProfileTag>()));
            world.Mapper.Map<ReputationProfileTagWriteDto, ReputationProfileTag>(Arg.Any<ReputationProfileTagWriteDto>(), Arg.Any<ReputationProfileTag>())
                .Returns(call =>
                {
                    ReputationProfileTag target = call.Arg<ReputationProfileTag>();
                    target.ReputationProfileFK = call.Arg<ReputationProfileTagWriteDto>().ReputationProfileFK;
                    target.ReputationTagFK = call.Arg<ReputationProfileTagWriteDto>().ReputationTagFK;
                    target.IsPublished = call.Arg<ReputationProfileTagWriteDto>().IsPublished;
                    return target;
                });

            await Service(world).UpdateAsync(
                stored.Id,
                new ReputationProfileTagWriteDto { Id = stored.Id, IsPublished = true },
                TestContext.Current.CancellationToken);

            Assert.Equal(stored.ReputationTagFK, tracked.ReputationTagFK);
            Assert.Equal(stored.ReputationProfileFK, tracked.ReputationProfileFK);
            Assert.True(tracked.IsPublished);
        }
    }
}
