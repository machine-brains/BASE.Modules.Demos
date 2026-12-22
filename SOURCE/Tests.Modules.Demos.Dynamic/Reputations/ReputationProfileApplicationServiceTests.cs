using App.Modules.Demos.Application.Domains.Reputations.Permissions;
using App.Modules.Demos.Application.Domains.Reputations.Services.Implementations;
using App.Modules.Demos.Application.Domains.Reputations.Structures.InTransit.Dtos;
using App.Modules.Demos.Domain.Domains.Creations.Structures.AtRest.Models;
using App.Modules.Demos.Domain.Domains.Reputations.Structures.AtRest.Entities.Implementations;
using App.Modules.Sys.Domains.Exceptions;
using App.Modules.Sys.Shared.Domains.Diagnostics;
using NSubstitute;

namespace Tests.Modules.Demos.Dynamic.Reputations
{
    /// <summary>The Reputation Profile service: the tag filter and count, what a read shows, and the all-or-nothing tag writes.</summary>
    /// <remarks>
    /// Objective: prove, over in-memory rows, that a filter on a private tag cannot reveal or count another person's profile,
    /// that a read shows only the tags the caller may see, and that a save reconciles the join rows exactly (archive what is
    /// gone, restore an archived pair, add what is new, start new assignments private).
    /// </remarks>
    public sealed class ReputationProfileApplicationServiceTests
    {
        private static ReputationProfileApplicationService Service(ReputationWorld world) =>
            new(
                world.ProfileRepository,
                world.AssignmentRepository,
                world.LinkRepository,
                world.Policy(),
                world.ChildRules(),
                new PassThroughAtomicWriteService(),
                world.Mapper,
                Substitute.For<IAppLogger>());

        private static Guid[] Ids(IQueryable<ReputationProfileReadDto> query) =>
            query.Select(profile => profile.Id).ToList().OrderBy(id => id).ToArray();

        [Fact]
        public void FilteringByAPrivateTagAsAnOutsiderFindsOnlyPublishedAssignments()
        {
            ReputationWorld world = new();
            ReputationProfileApplicationService service = Service(world);

            IQueryable<ReputationProfileReadDto> found = service.QueryUnderTag(ReputationWorld.SeekersId);

            Assert.Equal(new[] { ReputationWorld.ProfileTwoId }, Ids(found));
            Assert.Single(found);
        }

        [Fact]
        public void TheCountOfAFilteredListFollowsTheFilterNotTheWholeList()
        {
            ReputationWorld world = new();
            ReputationProfileApplicationService service = Service(world);

            Assert.Equal(3, service.Query().Count());
            Assert.Single(service.QueryUnderTag(ReputationWorld.SeekersId));
        }

        [Fact]
        public void FilteringByAPrivateTagAsTheOwnerAlsoFindsTheirOwnUnpublishedProfile()
        {
            ReputationWorld world = new ReputationWorld().AsOwnerOfProfileOne();
            ReputationProfileApplicationService service = Service(world);

            Guid[] found = Ids(service.QueryUnderTag(ReputationWorld.SeekersId));

            Assert.Contains(ReputationWorld.ProfileOneId, found);
            Assert.Contains(ReputationWorld.ProfileTwoId, found);
            Assert.DoesNotContain(ReputationWorld.ProfileThreeId, found);
        }

        [Fact]
        public void ATagFilterMatchesTheTagAndEveryTagBeneathItButNotALookAlikePath()
        {
            ReputationWorld world = new ReputationWorld().WithPermissions(ReputationProfilesPermissionsGroup.Edit);
            ReputationProfileApplicationService service = Service(world);

            Guid[] underSeekers = Ids(service.QueryUnderTag(ReputationWorld.SeekersId));
            Guid[] underSeekersExtra = Ids(service.QueryUnderTag(ReputationWorld.SeekersExtraId));

            // Profile Three carries Believers (beneath Seekers) and Seekers extra (a different tag whose path merely starts with the same letters).
            Assert.Equal(3, underSeekers.Length);
            Assert.Equal(new[] { ReputationWorld.ProfileThreeId }, underSeekersExtra);
        }

        [Fact]
        public void AnUnknownTagGivesAnEmptyListNotAnError()
        {
            ReputationProfileApplicationService service = Service(new ReputationWorld());

            Assert.Empty(service.QueryUnderTag(Guid.NewGuid()).ToList());
            Assert.Empty(service.QueryUnderTag(Guid.Empty).ToList());
        }

        [Fact]
        public void ATagKeyFiltersLikeItsIdWithoutRegardToCaseAndAnUnknownKeyIsEmpty()
        {
            ReputationWorld world = new ReputationWorld().AsOwnerOfProfileOne();
            ReputationProfileApplicationService service = Service(world);

            Assert.Equal(Ids(service.QueryUnderTag(ReputationWorld.SeekersId)), Ids(service.QueryUnderTagKey("Seekers")));
            Assert.Equal(Ids(service.QueryUnderTag(ReputationWorld.CreatorsId)), Ids(service.QueryUnderTagKey(" creators ")));
            Assert.Empty(service.QueryUnderTagKey("no-such-tag").ToList());
            Assert.Empty(service.QueryUnderTagKey("seekers' OR 1=1 --").ToList());
        }

        [Fact]
        public void AReadShowsOnlyTheTagsTheCallerMaySee()
        {
            ReputationWorld outsiderWorld = new();
            ReputationWorld ownerWorld = new ReputationWorld().AsOwnerOfProfileOne();

            ReputationProfileReadDto asOutsider = Service(outsiderWorld).QueryById(ReputationWorld.ProfileOneId).Single();
            ReputationProfileReadDto asOwner = Service(ownerWorld).QueryById(ReputationWorld.ProfileOneId).Single();

            Assert.Equal(new[] { "Creators" }, asOutsider.Tags.Select(tag => tag.Title).ToArray());
            Assert.Equal(new[] { "Believers", "Creators" }, asOwner.Tags.Select(tag => tag.Title).OrderBy(title => title).ToArray());
        }

        [Fact]
        public async Task AddingAProfileIsRefusedWhenThePolicyRefuses()
        {
            ReputationWorld world = new ReputationWorld().AsUnrelatedPersona();
            ReputationProfileApplicationService service = Service(world);

            await Assert.ThrowsAsync<AuthorizationDeniedException>(() =>
                service.CreateAsync(new ReputationProfileWriteDto { Title = "New" }, TestContext.Current.CancellationToken));

            await world.ProfileRepository.DidNotReceive().CreateAsync(Arg.Any<ReputationProfile>(), Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task AddingAProfileWithAnUnknownTagWritesNothing()
        {
            ReputationWorld world = new ReputationWorld().WithPermissions(ReputationProfilesPermissionsGroup.Add);
            ReputationProfileApplicationService service = Service(world);

            await Assert.ThrowsAsync<ApplicationValidationException>(() => service.CreateAsync(
                new ReputationProfileWriteDto { Title = "New", TagIds = new[] { Guid.NewGuid() } },
                TestContext.Current.CancellationToken));

            await world.ProfileRepository.DidNotReceive().CreateAsync(Arg.Any<ReputationProfile>(), Arg.Any<CancellationToken>());
            await world.AssignmentRepository.DidNotReceive().CreateAsync(Arg.Any<ReputationProfileTag>(), Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task AddingAProfileWithTwoTagsWritesTheProfileAndBothJoinsPrivate()
        {
            ReputationWorld world = new ReputationWorld().WithPermissions(ReputationProfilesPermissionsGroup.Add);
            world.Mapper.Map<ReputationProfileWriteDto, ReputationProfile>(Arg.Any<ReputationProfileWriteDto>())
                .Returns(call => new ReputationProfile { Title = call.Arg<ReputationProfileWriteDto>().Title });
            world.ProfileRepository.CreateAsync(Arg.Any<ReputationProfile>(), Arg.Any<CancellationToken>())
                .Returns(call => Task.FromResult(call.Arg<ReputationProfile>()));
            world.AssignmentRepository.CreateAsync(Arg.Any<ReputationProfileTag>(), Arg.Any<CancellationToken>())
                .Returns(call => Task.FromResult(call.Arg<ReputationProfileTag>()));
            ReputationProfileApplicationService service = Service(world);

            await service.CreateAsync(
                new ReputationProfileWriteDto { Title = "New", TagIds = new[] { ReputationWorld.CreatorsId, ReputationWorld.BelieversId } },
                TestContext.Current.CancellationToken);

            await world.ProfileRepository.Received(1).CreateAsync(Arg.Any<ReputationProfile>(), Arg.Any<CancellationToken>());
            await world.AssignmentRepository.Received(2).CreateAsync(
                Arg.Is<ReputationProfileTag>(join => !join.IsPublished && join.ReputationProfileFK != Guid.Empty),
                Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task SavingWithoutATagListLeavesTheTagsAlone()
        {
            ReputationWorld world = new ReputationWorld().AsOwnerOfProfileOne();
            world.ProfileRepository.GetForUpdateAsync(ReputationWorld.ProfileOneId, Arg.Any<CancellationToken>())
                .Returns(world.Profiles[0]);
            world.ProfileRepository.UpdateAsync(Arg.Any<ReputationProfile>(), Arg.Any<CancellationToken>())
                .Returns(call => Task.FromResult(call.Arg<ReputationProfile>()));
            ReputationProfileApplicationService service = Service(world);

            await service.UpdateAsync(
                ReputationWorld.ProfileOneId,
                new ReputationProfileWriteDto { Title = "One, retold", TagIds = null },
                TestContext.Current.CancellationToken);

            await world.ProfileRepository.Received(1).UpdateAsync(Arg.Any<ReputationProfile>(), Arg.Any<CancellationToken>());
            await world.AssignmentRepository.DidNotReceive().CreateAsync(Arg.Any<ReputationProfileTag>(), Arg.Any<CancellationToken>());
            await world.AssignmentRepository.DidNotReceive().TransitionRecordStateAsync(Arg.Any<Guid>(), Arg.Any<string>(), Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task SavingATagListArchivesWhatIsGoneAndAddsWhatIsNew()
        {
            ReputationWorld world = new ReputationWorld().AsOwnerOfProfileOne();
            world.ProfileRepository.GetForUpdateAsync(ReputationWorld.ProfileOneId, Arg.Any<CancellationToken>())
                .Returns(world.Profiles[0]);
            world.ProfileRepository.UpdateAsync(Arg.Any<ReputationProfile>(), Arg.Any<CancellationToken>())
                .Returns(call => Task.FromResult(call.Arg<ReputationProfile>()));
            world.AssignmentRepository.CreateAsync(Arg.Any<ReputationProfileTag>(), Arg.Any<CancellationToken>())
                .Returns(call => Task.FromResult(call.Arg<ReputationProfileTag>()));
            ReputationProfileTag creatorsJoin = world.Assignments.Single(join => join.ReputationProfileFK == ReputationWorld.ProfileOneId && join.ReputationTagFK == ReputationWorld.CreatorsId);
            ReputationProfileApplicationService service = Service(world);

            // Profile One carries Creators and Believers. Keep Believers, drop Creators, add Seekers extra.
            await service.UpdateAsync(
                ReputationWorld.ProfileOneId,
                new ReputationProfileWriteDto { Title = "One", TagIds = new[] { ReputationWorld.BelieversId, ReputationWorld.SeekersExtraId } },
                TestContext.Current.CancellationToken);

            await world.AssignmentRepository.Received(1).TransitionRecordStateAsync(creatorsJoin.Id, "Archived", Arg.Any<CancellationToken>());
            await world.AssignmentRepository.Received(1).CreateAsync(
                Arg.Is<ReputationProfileTag>(join => join.ReputationTagFK == ReputationWorld.SeekersExtraId && !join.IsPublished),
                Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task SavingWhichTagsAreShownSetsTheSwitchOnTheCarriedAssignmentsAndStartsNewOnesAsNamed()
        {
            ReputationWorld world = new ReputationWorld().AsOwnerOfProfileOne();
            world.ProfileRepository.GetForUpdateAsync(ReputationWorld.ProfileOneId, Arg.Any<CancellationToken>())
                .Returns(world.Profiles[0]);
            world.ProfileRepository.UpdateAsync(Arg.Any<ReputationProfile>(), Arg.Any<CancellationToken>())
                .Returns(call => Task.FromResult(call.Arg<ReputationProfile>()));
            world.AssignmentRepository.CreateAsync(Arg.Any<ReputationProfileTag>(), Arg.Any<CancellationToken>())
                .Returns(call => Task.FromResult(call.Arg<ReputationProfileTag>()));
            world.AssignmentRepository.UpdateAsync(Arg.Any<ReputationProfileTag>(), Arg.Any<CancellationToken>())
                .Returns(call => Task.FromResult(call.Arg<ReputationProfileTag>()));
            ReputationProfileTag believersJoin = world.Assignments.Single(join => join.ReputationProfileFK == ReputationWorld.ProfileOneId && join.ReputationTagFK == ReputationWorld.BelieversId);
            ReputationProfileTag tracked = new() { Id = believersJoin.Id, ReputationProfileFK = believersJoin.ReputationProfileFK, ReputationTagFK = believersJoin.ReputationTagFK, IsPublished = believersJoin.IsPublished };
            world.AssignmentRepository.GetForUpdateAsync(believersJoin.Id, Arg.Any<CancellationToken>()).Returns(tracked);
            ReputationProfileApplicationService service = Service(world);

            await service.UpdateAsync(
                ReputationWorld.ProfileOneId,
                new ReputationProfileWriteDto
                {
                    Title = "One",
                    TagIds = new[] { ReputationWorld.CreatorsId, ReputationWorld.BelieversId, ReputationWorld.SeekersExtraId },
                    PublishedTagIds = new[] { ReputationWorld.BelieversId, ReputationWorld.SeekersExtraId },
                },
                TestContext.Current.CancellationToken);

            Assert.True(tracked.IsPublished);
            await world.AssignmentRepository.Received(1).CreateAsync(
                Arg.Is<ReputationProfileTag>(join => join.ReputationTagFK == ReputationWorld.SeekersExtraId && join.IsPublished),
                Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task OnlyACarriedTagCanBeNamedAsShown()
        {
            ReputationWorld world = new ReputationWorld().AsOwnerOfProfileOne();
            ReputationProfileApplicationService service = Service(world);

            await Assert.ThrowsAsync<ApplicationValidationException>(() => service.UpdateAsync(
                ReputationWorld.ProfileOneId,
                new ReputationProfileWriteDto { Title = "One", TagIds = new[] { ReputationWorld.CreatorsId }, PublishedTagIds = new[] { ReputationWorld.BelieversId } },
                TestContext.Current.CancellationToken));
        }

        [Fact]
        public async Task ATagThatWasRemovedEarlierIsRestoredNotDuplicated()
        {
            ReputationWorld world = new ReputationWorld().AsOwnerOfProfileOne();
            world.ProfileRepository.GetForUpdateAsync(ReputationWorld.ProfileOneId, Arg.Any<CancellationToken>())
                .Returns(world.Profiles[0]);
            world.ProfileRepository.UpdateAsync(Arg.Any<ReputationProfile>(), Arg.Any<CancellationToken>())
                .Returns(call => Task.FromResult(call.Arg<ReputationProfile>()));
            ReputationProfileTag archived = new() { Id = Guid.NewGuid(), ReputationProfileFK = ReputationWorld.ProfileOneId, ReputationTagFK = ReputationWorld.SeekersExtraId };
            world.AssignmentRepository.FindByPairIncludingArchivedAsync(ReputationWorld.ProfileOneId, ReputationWorld.SeekersExtraId, Arg.Any<CancellationToken>())
                .Returns(archived);
            ReputationProfileApplicationService service = Service(world);

            await service.UpdateAsync(
                ReputationWorld.ProfileOneId,
                new ReputationProfileWriteDto { Title = "One", TagIds = new[] { ReputationWorld.CreatorsId, ReputationWorld.BelieversId, ReputationWorld.SeekersExtraId } },
                TestContext.Current.CancellationToken);

            await world.AssignmentRepository.Received(1).TransitionRecordStateAsync(archived.Id, "Active", Arg.Any<CancellationToken>());
            await world.AssignmentRepository.DidNotReceive().CreateAsync(Arg.Any<ReputationProfileTag>(), Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task ATopTagCannotBeDroppedWhileACreationExists()
        {
            ReputationWorld world = new ReputationWorld().AsOwnerOfProfileOne();
            world.Creations.Add(new Creation { Id = Guid.NewGuid(), ReputationProfileId = ReputationWorld.ProfileOneId, Title = "A work" });
            world.ProfileRepository.GetForUpdateAsync(ReputationWorld.ProfileOneId, Arg.Any<CancellationToken>())
                .Returns(world.Profiles[0]);
            world.ProfileRepository.UpdateAsync(Arg.Any<ReputationProfile>(), Arg.Any<CancellationToken>())
                .Returns(call => Task.FromResult(call.Arg<ReputationProfile>()));
            ReputationProfileApplicationService service = Service(world);

            // Profile One carries Creators and Believers; the save drops Creators while a Creation remains.
            await Assert.ThrowsAsync<ApplicationValidationException>(() => service.UpdateAsync(
                ReputationWorld.ProfileOneId,
                new ReputationProfileWriteDto { Title = "One", TagIds = new[] { ReputationWorld.BelieversId } },
                TestContext.Current.CancellationToken));

            await world.AssignmentRepository.DidNotReceive().TransitionRecordStateAsync(Arg.Any<Guid>(), Arg.Any<string>(), Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task SomeoneElsesProfileCannotBeSaved()
        {
            ReputationWorld world = new ReputationWorld().AsOwnerOfProfileOne();
            ReputationProfileApplicationService service = Service(world);

            await Assert.ThrowsAsync<AuthorizationDeniedException>(() => service.UpdateAsync(
                ReputationWorld.ProfileThreeId,
                new ReputationProfileWriteDto { Title = "Three" },
                TestContext.Current.CancellationToken));
        }
    }
}
