using App.Modules.Demos.Application.Domains.Reputations.Permissions;
using App.Modules.Demos.Application.Domains.Reputations.Services.Implementations;
using App.Modules.Sys.Domains.Exceptions;

namespace Tests.Modules.Demos.Dynamic.Reputations
{
    /// <summary>Who may see which tags on a profile, and who may change a profile or the tag tree.</summary>
    /// <remarks>
    /// Objective: prove the Reputation privacy rule over in-memory rows exactly as the database will run it. A private
    /// (Seekers) assignment is visible to the person it belongs to and to an editor of every profile; to everyone else only
    /// once published. Invariant under test: a caller never sees another person's unpublished private tag.
    /// </remarks>
    public sealed class ReputationAccessPolicyTests
    {
        private static Guid[] VisibleAssignmentProfiles(ReputationAccessPolicy policy, Guid tagId) =>
            policy.QueryVisibleAssignments()
                .Where(assignment => assignment.ReputationTagFK == tagId)
                .Select(assignment => assignment.ReputationProfileFK)
                .OrderBy(profileId => profileId)
                .ToArray();

        [Fact]
        public void ASignedOutCallerSeesPublicTagsAndPublishedPrivateTagsOnly()
        {
            ReputationAccessPolicy policy = new ReputationWorld().Policy();

            Assert.Equal(new[] { ReputationWorld.ProfileOneId }, VisibleAssignmentProfiles(policy, ReputationWorld.CreatorsId));
            Assert.Equal(new[] { ReputationWorld.ProfileTwoId }, VisibleAssignmentProfiles(policy, ReputationWorld.BelieversId));
            Assert.False(policy.IsSignedIn);
            Assert.False(policy.CanEditProfile(ReputationWorld.ProfileOneId));
        }

        [Fact]
        public void AnUnrelatedPersonaSeesWhatASignedOutCallerSees()
        {
            ReputationAccessPolicy policy = new ReputationWorld().AsUnrelatedPersona().Policy();

            Assert.Equal(new[] { ReputationWorld.ProfileTwoId }, VisibleAssignmentProfiles(policy, ReputationWorld.BelieversId));
            Assert.False(policy.CanEditProfile(ReputationWorld.ProfileOneId));
        }

        [Fact]
        public void TheOwnerSeesTheirOwnUnpublishedPrivateTagButNotSomeoneElses()
        {
            ReputationAccessPolicy policy = new ReputationWorld().AsOwnerOfProfileOne().Policy();

            Guid[] believers = VisibleAssignmentProfiles(policy, ReputationWorld.BelieversId);

            Assert.Contains(ReputationWorld.ProfileOneId, believers);
            Assert.Contains(ReputationWorld.ProfileTwoId, believers);
            Assert.DoesNotContain(ReputationWorld.ProfileThreeId, believers);
            Assert.True(policy.CanEditProfile(ReputationWorld.ProfileOneId));
            Assert.False(policy.CanEditProfile(ReputationWorld.ProfileThreeId));
        }

        [Fact]
        public void AHolderOfTheEditPermissionSeesEveryTag()
        {
            ReputationAccessPolicy policy = new ReputationWorld().WithPermissions(ReputationProfilesPermissionsGroup.Edit).Policy();

            Assert.Equal(3, VisibleAssignmentProfiles(policy, ReputationWorld.BelieversId).Length);
            Assert.True(policy.CanEditProfile(ReputationWorld.ProfileThreeId));
        }

        [Fact]
        public void ADisabledTagIsListedOnlyForAnAdministrator()
        {
            ReputationWorld world = new();
            world.Believers.Enabled = false;

            Assert.DoesNotContain(world.Policy().QueryVisibleTags().ToList(), tag => tag.Id == ReputationWorld.BelieversId);
            Assert.Contains(world.WithPermissions(ReputationTagsPermissionsGroup.Administer).Policy().QueryVisibleTags().ToList(), tag => tag.Id == ReputationWorld.BelieversId);
        }

        [Fact]
        public async Task ASignedOutCallerIsAskedToSignInBeforeAnyWrite()
        {
            ReputationAccessPolicy policy = new ReputationWorld().Policy();

            await Assert.ThrowsAsync<AuthenticationRequiredException>(() => policy.DemandAddProfileAsync(TestContext.Current.CancellationToken));
            await Assert.ThrowsAsync<AuthenticationRequiredException>(() => policy.DemandEditProfileAsync(ReputationWorld.ProfileOneId, TestContext.Current.CancellationToken));
            await Assert.ThrowsAsync<AuthenticationRequiredException>(() => policy.DemandAddTagAsync(TestContext.Current.CancellationToken));
            await Assert.ThrowsAsync<AuthenticationRequiredException>(() => policy.DemandAdministerTagsAsync(TestContext.Current.CancellationToken));
        }

        [Fact]
        public async Task AnUnrelatedPersonaMayNotChangeAProfileOrTheTagTree()
        {
            ReputationAccessPolicy policy = new ReputationWorld().AsUnrelatedPersona().Policy();

            await Assert.ThrowsAsync<AuthorizationDeniedException>(() => policy.DemandAddProfileAsync(TestContext.Current.CancellationToken));
            await Assert.ThrowsAsync<AuthorizationDeniedException>(() => policy.DemandEditProfileAsync(ReputationWorld.ProfileOneId, TestContext.Current.CancellationToken));
            await Assert.ThrowsAsync<AuthorizationDeniedException>(() => policy.DemandAddTagAsync(TestContext.Current.CancellationToken));
            await Assert.ThrowsAsync<AuthorizationDeniedException>(() => policy.DemandAdministerTagsAsync(TestContext.Current.CancellationToken));
        }

        [Fact]
        public async Task TheOwnerMayEditTheirProfileAndAddASubTagButNotAdministerTags()
        {
            ReputationAccessPolicy policy = new ReputationWorld().AsOwnerOfProfileOne().Policy();

            await policy.DemandEditProfileAsync(ReputationWorld.ProfileOneId, TestContext.Current.CancellationToken);
            await policy.DemandAddTagAsync(TestContext.Current.CancellationToken);
            await Assert.ThrowsAsync<AuthorizationDeniedException>(() => policy.DemandEditProfileAsync(ReputationWorld.ProfileThreeId, TestContext.Current.CancellationToken));
            await Assert.ThrowsAsync<AuthorizationDeniedException>(() => policy.DemandAdministerTagsAsync(TestContext.Current.CancellationToken));
        }

        [Fact]
        public async Task TheAddPermissionAllowsAddingAProfileAndASubTag()
        {
            ReputationAccessPolicy policy = new ReputationWorld().WithPermissions(ReputationProfilesPermissionsGroup.Add).Policy();

            await policy.DemandAddProfileAsync(TestContext.Current.CancellationToken);
            await policy.DemandAddTagAsync(TestContext.Current.CancellationToken);
        }
    }
}
