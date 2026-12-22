using App.Modules.Demos.Application.Domains.Reputations.Structures.InTransit.Dtos;
using App.Modules.Sys.Application.Domains.Trees.Structures.InTransit.Dtos;
using App.Modules.Sys.Shared.Domains.Application;

namespace App.Modules.Demos.Application.Domains.Reputations.Services
{
    /// <summary>Application service contract for the Reputation Tag tree: CRUST plus the tree read.</summary>
    /// <remarks>
    /// <para>
    /// Objective: the tag picker and the hub read the tree one level at a time (<c>roots</c>, <c>children</c>,
    /// <c>matches</c> with their path, <c>ancestors</c>), exactly as every large hierarchy is read.
    /// </para>
    /// <para>
    /// Invariant: the tree is shared vocabulary, so the read is open to every caller; what is private is a profile's use of
    /// a tag, which lives on the join and is never part of this answer.
    /// </para>
    /// </remarks>
    public interface IReputationTagApplicationService
        : ICrudStateAppService<ReputationTagReadDto, ReputationTagWriteDto, ReputationTagWriteDto>
    {
        /// <summary>Answers one tree question: a page of the top level, one tag's children, matches with their path, or named tags with their ancestors.</summary>
        /// <param name="request">The question.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The nodes that answer the question.</returns>
        /// <exception cref="ArgumentException">The question is malformed.</exception>
        Task<TreePageDto> ReadTreeAsync(TreeReadRequestDto request, CancellationToken cancellationToken = default);
    }
}
