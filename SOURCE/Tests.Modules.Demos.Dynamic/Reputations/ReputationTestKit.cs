using App.Modules.Demos.Application.Domains.Reputations.Models;
using App.Modules.Demos.Application.Domains.Reputations.Services.Implementations;
using App.Modules.Demos.Application.Domains.Reputations.Structures.InTransit.Dtos;
using App.Modules.Demos.Domain.Domains.Contributions.Repositories;
using App.Modules.Demos.Domain.Domains.Contributions.Structures.AtRest.Entities;
using App.Modules.Demos.Domain.Domains.Creations.Structures.AtRest.Models;
using App.Modules.Demos.Domain.Domains.Creators.Repositories;
using App.Modules.Demos.Domain.Domains.Discoverers.Repositories;
using App.Modules.Demos.Domain.Domains.Discoveries.Structures.AtRest.Entities;
using App.Modules.Demos.Domain.Domains.Reputations.Repositories;
using App.Modules.Demos.Domain.Domains.Reputations.Structures.AtRest.Entities.Implementations;
using App.Modules.Demos.Shared.Domains.RecordTypes.Constants;
using App.Modules.Sys.Application.Domains.Users.Context.Services;
using App.Modules.Sys.Domain.Domains.PersonaProfiles.Models.Implementations;
using App.Modules.Sys.Domain.Domains.PersonaProfiles.Repositories;
using App.Modules.Sys.Infrastructure.Services;
using App.Modules.Sys.Shared.Domains.AccessControl.Models.Enums;
using App.Modules.Sys.Shared.Domains.AccessControl.Services;
using App.Modules.Sys.Shared.Shared.Domains.Identity;
using NSubstitute;

namespace Tests.Modules.Demos.Dynamic.Reputations
{
    /// <summary>Runs the work of an atomic write straight through, so a service test sees every repository call it would make.</summary>
    internal sealed class PassThroughAtomicWriteService : IAtomicWriteService
    {
        /// <inheritdoc/>
        public Task<TResult> ExecuteAsync<TResult>(
            Type entityType,
            Func<CancellationToken, Task<TResult>> work,
            CancellationToken cancellationToken = default) => work(cancellationToken);
    }

    /// <summary>
    /// One small world for the Reputation tests: a few tags, profiles and joins held in memory, a caller who can be signed out,
    /// an unrelated Persona, the owner of a profile or an administrator, and the real access policy over them.
    /// </summary>
    /// <remarks>
    /// Objective: the privacy rule is a LINQ rule over repository queries, so it is proved here over in-memory lists exactly
    /// as the database will run it. Shape of the world: Creators (public) and Seekers (private by default) with a Believers
    /// sub-tag beneath it; profile One carries Creators and an unpublished Believers; profile Two carries a published
    /// Believers; profile Three carries an unpublished Believers.
    /// </remarks>
    internal sealed class ReputationWorld
    {
        public static readonly Guid CreatorsId = Guid.Parse("a0000000-0000-0000-0000-000000000001");
        public static readonly Guid SeekersId = Guid.Parse("a0000000-0000-0000-0000-000000000002");
        public static readonly Guid BelieversId = Guid.Parse("a0000000-0000-0000-0000-000000000003");
        public static readonly Guid SeekersExtraId = Guid.Parse("a0000000-0000-0000-0000-000000000004");
        public static readonly Guid ProfileOneId = Guid.Parse("b0000000-0000-0000-0000-000000000001");
        public static readonly Guid ProfileTwoId = Guid.Parse("b0000000-0000-0000-0000-000000000002");
        public static readonly Guid ProfileThreeId = Guid.Parse("b0000000-0000-0000-0000-000000000003");

        public ReputationWorld()
        {
            this.Creators = new ReputationTag { Id = CreatorsId, Key = "creators", Title = "Creators", Path = "/creators/", DisplayPath = "Creators", Enabled = true };
            this.Seekers = new ReputationTag { Id = SeekersId, Key = "seekers", Title = "Seekers", Path = "/seekers/", DisplayPath = "Seekers", IsPrivateByDefault = true, Enabled = true };
            this.Believers = new ReputationTag { Id = BelieversId, Key = "believers", Title = "Believers", ParentFK = SeekersId, Path = "/seekers/believers/", DisplayPath = "Seekers > Believers", IsPrivateByDefault = true, Enabled = true };
            this.SeekersExtra = new ReputationTag { Id = SeekersExtraId, Key = "seekers-extra", Title = "Seekers extra", Path = "/seekers-extra/", DisplayPath = "Seekers extra", Enabled = true };
            this.Tags.AddRange(new[] { this.Creators, this.Seekers, this.Believers, this.SeekersExtra });

            this.Profiles.Add(new ReputationProfile { Id = ProfileOneId, Title = "One" });
            this.Profiles.Add(new ReputationProfile { Id = ProfileTwoId, Title = "Two" });
            this.Profiles.Add(new ReputationProfile { Id = ProfileThreeId, Title = "Three" });

            this.Assignments.Add(this.Join(ProfileOneId, this.Creators, published: false));
            this.Assignments.Add(this.Join(ProfileOneId, this.Believers, published: false));
            this.Assignments.Add(this.Join(ProfileTwoId, this.Believers, published: true));
            this.Assignments.Add(this.Join(ProfileThreeId, this.Believers, published: false));
            this.Assignments.Add(this.Join(ProfileThreeId, this.SeekersExtra, published: false));

            this.AssignmentRepository.Query().Returns(_ => this.Assignments.AsQueryable());
            this.TagRepository.Query().Returns(_ => this.Tags.AsQueryable());
            this.ProfileRepository.Query().Returns(_ => this.Profiles.AsQueryable());
            this.LinkRepository.Query().Returns(_ => this.Links.AsQueryable());
            this.CreationRepository.Query().Returns(_ => this.Creations.AsQueryable());
            this.DiscoveryRepository.Query().Returns(_ => this.Discoveries.AsQueryable());
            this.ContributionRepository.Query().Returns(_ => this.Contributions.AsQueryable());
            this.User.IsAuthenticated.Returns(_ => this.SignedIn);
            this.User.CurrentUserId.Returns(this.UserId);
            this.Context.Current.Returns(_ => new Participation(this.PersonaId, Guid.NewGuid(), Guid.NewGuid(), DateTime.UtcNow, this.SignedIn));
            this.Permissions.HasPermission(Arg.Any<Guid>(), Arg.Any<string>(), Arg.Any<RoleScope>(), Arg.Any<Guid?>())
                .Returns(call => this.Granted.Contains(call.ArgAt<string>(1)));
            this.Permissions.HasPermissionAsync(Arg.Any<Guid>(), Arg.Any<string>(), Arg.Any<RoleScope>(), Arg.Any<Guid?>(), Arg.Any<CancellationToken>())
                .Returns(call => Task.FromResult(this.Granted.Contains(call.ArgAt<string>(1))));
            this.Mapper.ProjectTo<ReputationProfileSource, ReputationProfileReadDto>(Arg.Any<IQueryable<ReputationProfileSource>>())
                .Returns(call => call.Arg<IQueryable<ReputationProfileSource>>().Select(source => new ReputationProfileReadDto
                {
                    Id = source.Profile.Id,
                    Title = source.Profile.Title,
                    Tags = source.Assignments
                        .Select(assignment => new ReputationProfileTagSummaryDto
                        {
                            Id = assignment.ReputationTagFK,
                            Title = assignment.ReputationTag!.Title,
                            IsPublished = assignment.IsPublished,
                        })
                        .ToList(),
                }));
            this.Mapper.ProjectTo<ReputationTag, ReputationTagReadDto>(Arg.Any<IQueryable<ReputationTag>>())
                .Returns(call => call.Arg<IQueryable<ReputationTag>>().Select(tag => new ReputationTagReadDto { Id = tag.Id, Title = tag.Title, Path = tag.Path }));
        }

        public ReputationTag Creators { get; }

        public ReputationTag Seekers { get; }

        public ReputationTag Believers { get; }

        public ReputationTag SeekersExtra { get; }

        public List<ReputationTag> Tags { get; } = new();

        public List<ReputationProfile> Profiles { get; } = new();

        public List<ReputationProfileTag> Assignments { get; } = new();

        public List<PersonaProfileLink> Links { get; } = new();

        public List<Creation> Creations { get; } = new();

        public List<Discovery> Discoveries { get; } = new();

        public List<Contribution> Contributions { get; } = new();

        public HashSet<string> Granted { get; } = new(StringComparer.Ordinal);

        public bool SignedIn { get; set; }

        public Guid UserId { get; } = Guid.NewGuid();

        public Guid PersonaId { get; set; } = Guid.NewGuid();

        public IReputationProfileTagRepository AssignmentRepository { get; } = Substitute.For<IReputationProfileTagRepository>();

        public IReputationTagRepository TagRepository { get; } = Substitute.For<IReputationTagRepository>();

        public IReputationProfileRepository ProfileRepository { get; } = Substitute.For<IReputationProfileRepository>();

        public IPersonaProfileLinkRepository LinkRepository { get; } = Substitute.For<IPersonaProfileLinkRepository>();

        public ICreationRepository CreationRepository { get; } = Substitute.For<ICreationRepository>();

        public IDiscoveryRepository DiscoveryRepository { get; } = Substitute.For<IDiscoveryRepository>();

        public IContributionRepository ContributionRepository { get; } = Substitute.For<IContributionRepository>();

        public IUserContextService User { get; } = Substitute.For<IUserContextService>();

        public IActiveContextAccessor Context { get; } = Substitute.For<IActiveContextAccessor>();

        public IPermissionEvaluationService Permissions { get; } = Substitute.For<IPermissionEvaluationService>();

        public IObjectMappingService Mapper { get; } = Substitute.For<IObjectMappingService>();

        /// <summary>Signs in a caller whose active Persona is not linked to any profile.</summary>
        public ReputationWorld AsUnrelatedPersona()
        {
            this.SignedIn = true;
            return this;
        }

        /// <summary>Signs in a caller whose active Persona is linked to profile One.</summary>
        public ReputationWorld AsOwnerOfProfileOne()
        {
            this.SignedIn = true;
            this.Links.Add(new PersonaProfileLink { Id = Guid.NewGuid(), PersonaId = this.PersonaId, ProfileTypeKey = DemosRecordTypeKeyConstants.ReputationProfile, ProfileId = ProfileOneId });
            return this;
        }

        /// <summary>Signs in a caller who holds the permissions with the given keys.</summary>
        public ReputationWorld WithPermissions(params string[] keys)
        {
            this.SignedIn = true;
            foreach (string key in keys)
            {
                this.Granted.Add(key);
            }

            return this;
        }

        /// <summary>Builds the real access policy over this world.</summary>
        public ReputationAccessPolicy Policy() =>
            new(this.AssignmentRepository, this.TagRepository, this.LinkRepository, this.Permissions, this.User, this.Context);

        /// <summary>Builds the real child rules (a child adds its top tag; a top tag stays while a child exists) over this world.</summary>
        public ReputationChildRules ChildRules() =>
            new(
                this.ProfileRepository,
                this.TagRepository,
                this.AssignmentRepository,
                this.CreationRepository,
                this.DiscoveryRepository,
                this.ContributionRepository,
                this.Policy());

        private ReputationProfileTag Join(Guid profileId, ReputationTag tag, bool published) =>
            new()
            {
                Id = Guid.NewGuid(),
                ReputationProfileFK = profileId,
                ReputationTagFK = tag.Id,
                ReputationTag = tag,
                IsPublished = published,
            };
    }
}
