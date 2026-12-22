using App.Modules.Sys.Substrate.Domains.Records.Models;
using App.Modules.Sys.Shared.Domains.Persistence.Models;

namespace App.Modules.Demos.Application.Domains.Discoveries.Structures.InTransit.Dtos
{
    /// <summary>
    /// Read DTO for <c>Discovery</c>. Returned by all GET endpoints and IQueryable projections.
    /// </summary>
    public class DiscoveryReadDto : DiscoveryWriteDto, IHasGuidId, IAggregateRootDto
    {
        /// <summary>The classification level; when adding, none means the default of the record type.</summary>
        public Guid? ClassificationLevelFK { get; set; }

        /// <inheritdoc/>
        public Guid Id { get; set; }
    }
}
