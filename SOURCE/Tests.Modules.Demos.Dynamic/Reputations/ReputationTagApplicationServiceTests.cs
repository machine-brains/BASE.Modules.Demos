using App.Modules.Demos.Application.Domains.Reputations.Permissions;
using App.Modules.Demos.Application.Domains.Reputations.Services.Implementations;
using App.Modules.Demos.Application.Domains.Reputations.Structures.InTransit.Dtos;
using App.Modules.Demos.Domain.Domains.Reputations.Structures.AtRest.Entities.Implementations;
using App.Modules.Sys.Domains.Exceptions;
using App.Modules.Sys.Shared.Domains.Diagnostics;
using NSubstitute;

namespace Tests.Modules.Demos.Dynamic.Reputations
{
    /// <summary>The Reputation Tag service: adding a sub-tag, moving a branch, refusing a cycle and locking the top tags.</summary>
    /// <remarks>
    /// Objective: prove the tree rules that make a branch one prefix match: a new tag's path is its parent's path plus its
    /// key, a private branch stays private, a move rewrites the whole branch, a tag can never become its own ancestor, and
    /// only an administrator renames, moves or removes a tag.
    /// </remarks>
    public sealed class ReputationTagApplicationServiceTests
    {
        private static ReputationTagApplicationService Service(ReputationWorld world) =>
            new(
                world.TagRepository,
                world.AssignmentRepository,
                world.Policy(),
                new PassThroughAtomicWriteService(),
                world.Mapper,
                Substitute.For<IAppLogger>());

        private static ReputationWorld OwnerWorld()
        {
            ReputationWorld world = new ReputationWorld().AsOwnerOfProfileOne();
            world.TagRepository.CreateAsync(Arg.Any<ReputationTag>(), Arg.Any<CancellationToken>())
                .Returns(call => Task.FromResult(call.Arg<ReputationTag>()));
            world.Mapper.Map<ReputationTagWriteDto, ReputationTag>(Arg.Any<ReputationTagWriteDto>())
                .Returns(call => new ReputationTag { Description = call.Arg<ReputationTagWriteDto>().Description });
            return world;
        }

        [Fact]
        public async Task ASubTagTakesItsParentsPathAndStaysPrivateBeneathAPrivateParent()
        {
            ReputationWorld world = OwnerWorld();
            ReputationTag? created = null;
            world.TagRepository.CreateAsync(Arg.Do<ReputationTag>(tag => created = tag), Arg.Any<CancellationToken>())
                .Returns(call => Task.FromResult(call.Arg<ReputationTag>()));

            await Service(world).CreateAsync(
                new ReputationTagWriteDto { Title = "Natural Philosophers", ParentId = ReputationWorld.BelieversId },
                TestContext.Current.CancellationToken);

            Assert.NotNull(created);
            Assert.Equal("natural-philosophers", created.Key);
            Assert.Equal("/seekers/believers/natural-philosophers/", created.Path);
            Assert.Equal("Seekers > Believers > Natural Philosophers", created.DisplayPath);
            Assert.Equal(ReputationWorld.BelieversId, created.ParentFK);
            Assert.True(created.IsPrivateByDefault);
            Assert.True(created.Enabled);
        }

        [Fact]
        public async Task ASubTagBeneathAPublicParentIsNotPrivate()
        {
            ReputationWorld world = OwnerWorld();
            ReputationTag? created = null;
            world.TagRepository.CreateAsync(Arg.Do<ReputationTag>(tag => created = tag), Arg.Any<CancellationToken>())
                .Returns(call => Task.FromResult(call.Arg<ReputationTag>()));

            await Service(world).CreateAsync(
                new ReputationTagWriteDto { Title = "Painters", ParentId = ReputationWorld.CreatorsId },
                TestContext.Current.CancellationToken);

            Assert.NotNull(created);
            Assert.Equal("/creators/painters/", created.Path);
            Assert.False(created.IsPrivateByDefault);
        }

        [Fact]
        public async Task ADerivedKeyThatIsTakenGetsANumberedSuffix()
        {
            ReputationWorld world = OwnerWorld();
            world.TagRepository.FindByKeyIncludingArchivedAsync("painters", Arg.Any<CancellationToken>())
                .Returns(new ReputationTag { Key = "painters" });
            ReputationTag? created = null;
            world.TagRepository.CreateAsync(Arg.Do<ReputationTag>(tag => created = tag), Arg.Any<CancellationToken>())
                .Returns(call => Task.FromResult(call.Arg<ReputationTag>()));

            await Service(world).CreateAsync(
                new ReputationTagWriteDto { Title = "Painters", ParentId = ReputationWorld.CreatorsId },
                TestContext.Current.CancellationToken);

            Assert.NotNull(created);
            Assert.Equal("painters-2", created.Key);
            Assert.Equal("/creators/painters-2/", created.Path);
        }

        [Fact]
        public async Task AnAuthoredKeyThatIsTakenIsRefused()
        {
            ReputationWorld world = OwnerWorld();
            world.TagRepository.FindByKeyIncludingArchivedAsync("painters", Arg.Any<CancellationToken>())
                .Returns(new ReputationTag { Key = "painters" });

            await Assert.ThrowsAsync<ApplicationValidationException>(() => Service(world).CreateAsync(
                new ReputationTagWriteDto { Title = "Painters", Key = "painters", ParentId = ReputationWorld.CreatorsId },
                TestContext.Current.CancellationToken));

            await world.TagRepository.DidNotReceive().CreateAsync(Arg.Any<ReputationTag>(), Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task ATopTagCannotBeCreatedThroughTheService()
        {
            ReputationWorld world = OwnerWorld();

            await Assert.ThrowsAsync<ApplicationValidationException>(() => Service(world).CreateAsync(
                new ReputationTagWriteDto { Title = "Another top tag", ParentId = null },
                TestContext.Current.CancellationToken));
        }

        [Fact]
        public async Task ASubTagCannotBeAddedByACallerWhoMayNotEditAProfile()
        {
            ReputationWorld world = new ReputationWorld().AsUnrelatedPersona();

            await Assert.ThrowsAsync<AuthorizationDeniedException>(() => Service(world).CreateAsync(
                new ReputationTagWriteDto { Title = "Painters", ParentId = ReputationWorld.CreatorsId },
                TestContext.Current.CancellationToken));
        }

        [Fact]
        public async Task RenamingOrMovingNeedsTheAdministrationPermission()
        {
            ReputationWorld world = OwnerWorld();

            await Assert.ThrowsAsync<AuthorizationDeniedException>(() => Service(world).UpdateAsync(
                ReputationWorld.BelieversId,
                new ReputationTagWriteDto { Title = "Faithful", ParentId = ReputationWorld.SeekersId },
                TestContext.Current.CancellationToken));
            await Assert.ThrowsAsync<AuthorizationDeniedException>(() => Service(world).TransitionRecordStateAsync(
                ReputationWorld.BelieversId, "Archived", TestContext.Current.CancellationToken));
        }

        [Fact]
        public async Task MovingATagBeneathItsOwnSubTagIsRefusedAsACycle()
        {
            ReputationWorld world = new ReputationWorld().WithPermissions(ReputationTagsPermissionsGroup.Administer);
            ReputationTag stoics = new()
            {
                Id = Guid.NewGuid(), Key = "stoics", Title = "Stoics", ParentFK = ReputationWorld.BelieversId,
                Path = "/seekers/believers/stoics/", DisplayPath = "Seekers > Believers > Stoics", IsPrivateByDefault = true, Enabled = true,
            };
            world.Tags.Add(stoics);
            world.TagRepository.GetBranchForUpdateAsync(ReputationWorld.BelieversId, Arg.Any<CancellationToken>())
                .Returns(new List<ReputationTag> { world.Believers, stoics });

            await Assert.ThrowsAsync<ApplicationValidationException>(() => Service(world).UpdateAsync(
                ReputationWorld.BelieversId,
                new ReputationTagWriteDto { Title = "Believers", ParentId = stoics.Id },
                TestContext.Current.CancellationToken));

            await world.TagRepository.DidNotReceive().UpdateAsync(Arg.Any<ReputationTag>(), Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task MovingABranchRewritesEveryPathInIt()
        {
            ReputationWorld world = new ReputationWorld().WithPermissions(ReputationTagsPermissionsGroup.Administer);
            ReputationTag stoics = new()
            {
                Id = Guid.NewGuid(), Key = "stoics", Title = "Stoics", ParentFK = ReputationWorld.BelieversId,
                Path = "/seekers/believers/stoics/", DisplayPath = "Seekers > Believers > Stoics", IsPrivateByDefault = true, Enabled = true,
            };
            world.Tags.Add(stoics);
            world.TagRepository.GetBranchForUpdateAsync(ReputationWorld.BelieversId, Arg.Any<CancellationToken>())
                .Returns(new List<ReputationTag> { world.Believers, stoics });
            world.TagRepository.UpdateAsync(Arg.Any<ReputationTag>(), Arg.Any<CancellationToken>())
                .Returns(call => Task.FromResult(call.Arg<ReputationTag>()));

            // Believers moves from beneath Seekers (private) to beneath Creators (public).
            await Service(world).UpdateAsync(
                ReputationWorld.BelieversId,
                new ReputationTagWriteDto { Title = "Believers", ParentId = ReputationWorld.CreatorsId },
                TestContext.Current.CancellationToken);

            Assert.Equal("/creators/believers/", world.Believers.Path);
            Assert.Equal("Creators > Believers", world.Believers.DisplayPath);
            Assert.Equal(ReputationWorld.CreatorsId, world.Believers.ParentFK);
            Assert.Equal("/creators/believers/stoics/", stoics.Path);
            Assert.Equal("Creators > Believers > Stoics", stoics.DisplayPath);
            Assert.False(world.Believers.IsPrivateByDefault);
            Assert.False(stoics.IsPrivateByDefault);
            await world.TagRepository.Received(2).UpdateAsync(Arg.Any<ReputationTag>(), Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task RenamingATagRewritesDisplayPathsButNotStoredPaths()
        {
            ReputationWorld world = new ReputationWorld().WithPermissions(ReputationTagsPermissionsGroup.Administer);
            ReputationTag stoics = new()
            {
                Id = Guid.NewGuid(), Key = "stoics", Title = "Stoics", ParentFK = ReputationWorld.BelieversId,
                Path = "/seekers/believers/stoics/", DisplayPath = "Seekers > Believers > Stoics", IsPrivateByDefault = true, Enabled = true,
            };
            world.Tags.Add(stoics);
            world.TagRepository.GetBranchForUpdateAsync(ReputationWorld.BelieversId, Arg.Any<CancellationToken>())
                .Returns(new List<ReputationTag> { world.Believers, stoics });
            world.TagRepository.UpdateAsync(Arg.Any<ReputationTag>(), Arg.Any<CancellationToken>())
                .Returns(call => Task.FromResult(call.Arg<ReputationTag>()));

            await Service(world).UpdateAsync(
                ReputationWorld.BelieversId,
                new ReputationTagWriteDto { Title = "The Faithful", ParentId = ReputationWorld.SeekersId },
                TestContext.Current.CancellationToken);

            Assert.Equal("/seekers/believers/", world.Believers.Path);
            Assert.Equal("Seekers > The Faithful", world.Believers.DisplayPath);
            Assert.Equal("/seekers/believers/stoics/", stoics.Path);
            Assert.Equal("Seekers > The Faithful > Stoics", stoics.DisplayPath);
            Assert.True(stoics.IsPrivateByDefault);
        }

        [Fact]
        public async Task ATopTagCannotBeRenamedMovedOrRemoved()
        {
            ReputationWorld world = new ReputationWorld().WithPermissions(ReputationTagsPermissionsGroup.Administer);
            world.TagRepository.GetBranchForUpdateAsync(ReputationWorld.SeekersId, Arg.Any<CancellationToken>())
                .Returns(new List<ReputationTag> { world.Seekers });

            await Assert.ThrowsAsync<ApplicationValidationException>(() => Service(world).UpdateAsync(
                ReputationWorld.SeekersId,
                new ReputationTagWriteDto { Title = "Seekers renamed", ParentId = ReputationWorld.CreatorsId },
                TestContext.Current.CancellationToken));
            await Assert.ThrowsAsync<ApplicationValidationException>(() => Service(world).TransitionRecordStateAsync(
                ReputationWorld.SeekersId, "Archived", TestContext.Current.CancellationToken));
        }

        [Fact]
        public async Task ATagWithSubTagsOrProfilesIsNotRemoved()
        {
            ReputationWorld world = new ReputationWorld().WithPermissions(ReputationTagsPermissionsGroup.Administer);

            // Believers has profiles using it, so it stays; Seekers extra is a top tag, so it stays for that reason.
            await Assert.ThrowsAsync<ApplicationValidationException>(() => Service(world).TransitionRecordStateAsync(
                ReputationWorld.BelieversId, "Archived", TestContext.Current.CancellationToken));
            await Assert.ThrowsAsync<ApplicationValidationException>(() => Service(world).TransitionRecordStateAsync(
                ReputationWorld.SeekersExtraId, "Archived", TestContext.Current.CancellationToken));
        }
    }
}
