using App.Modules.Sys.Substrate.Domains.Records.Models;
namespace App.Modules.Demos.Application.Domains.Reputations.Structures.InTransit.Dtos
{
    /// <summary>One tag a Reputation Profile carries, as the profile's own read shows it.</summary>
    /// <remarks>
    /// <para>
    /// Objective: a profile card and a profile page show the tags beside the story without a second request.
    /// Constellation: <c>ReputationProfileReadDto.Tags</c> is built from the assignments the caller may see
    /// (<c>ReputationAccessPolicy.QueryVisibleAssignments</c>), so a private tag the caller may not see is simply not in the list.
    /// </para>
    /// <para>
    /// Invariant: <see cref="Id"/> is the tag's id, not the join's; the join is edited through its own resource.
    /// </para>
    /// </remarks>
    public class ReputationProfileTagSummaryDto : IRecordLinkDto
    {
        /// <summary>Gets or sets the tag's id.</summary>
        public Guid Id { get; set; }

        /// <summary>Gets or sets the tag's title.</summary>
        public string Title { get; set; } = string.Empty;

        /// <summary>Gets or sets the tag's place in the tree, written in titles (for example "Seekers &gt; Believers").</summary>
        public string Path { get; set; } = string.Empty;

        /// <summary>Gets or sets whether the person chose to show this tag to everyone.</summary>
        public bool IsPublished { get; set; }

        /// <summary>Gets or sets whether the tag starts private, so a client can tell a private assignment from a public tag.</summary>
        public bool IsPrivateByDefault { get; set; }
    }
}
