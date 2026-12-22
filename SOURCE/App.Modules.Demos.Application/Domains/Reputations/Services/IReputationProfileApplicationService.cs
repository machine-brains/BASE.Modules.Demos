using App.Modules.Demos.Application.Domains.Reputations.Structures.InTransit.Dtos;
using App.Modules.Sys.Shared.Domains.Application;

namespace App.Modules.Demos.Application.Domains.Reputations.Services
{
    /// <summary>Application service contract for Reputation Profile CRUST operations, plus the branch filter.</summary>
    /// <remarks>
    /// <para>
    /// Objective: one place answers "the profiles under this tag" (a tag and every tag beneath it), so the list, the
    /// summaries and the count cannot disagree. The controller narrows its list through <see cref="QueryUnderTag"/>; the
    /// rest of the contract is the standard CRUST seam.
    /// </para>
    /// <para>
    /// Invariant: every query this service returns shows only the tags the caller may see, so a filter on a private tag
    /// can match only a profile whose assignment the caller may see.
    /// </para>
    /// </remarks>
    public interface IReputationProfileApplicationService
        : ICrudStateAppService<ReputationProfileReadDto, ReputationProfileWriteDto, ReputationProfileWriteDto>
    {
        /// <summary>The profiles that carry the tag or any tag beneath it, among the assignments the caller may see.</summary>
        /// <param name="tagId">The tag at the top of the branch.</param>
        /// <returns>A governed query; empty when the tag does not exist or is not visible.</returns>
        IQueryable<ReputationProfileReadDto> QueryUnderTag(Guid tagId);

        /// <summary>The same branch filter, addressing the tag by its stable key (for example <c>courage</c>) instead of its id.</summary>
        /// <param name="tagKey">The tag's key; matched without regard to case. Never joined into query text: it is compared as a value.</param>
        /// <returns>A governed query; empty when no visible tag has that key.</returns>
        IQueryable<ReputationProfileReadDto> QueryUnderTagKey(string tagKey);
    }
}
