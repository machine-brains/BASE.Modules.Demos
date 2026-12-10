using App.Modules.Sys.Substrate.Domains.Graphs.Models;
using App.Modules.Sys.Substrate.Domains.Graphs.Services;

namespace App.Modules.Demos.Application.Domains.Relationships.Services.Implementations
{
	/// <summary>Declares Demos' influence types into the neutral Sys relationship vocabulary.</summary>
	/// <remarks>
	/// Objective: Sys owns the list and cannot reference Demos, so Demos declares what it can store and the Sys seeder
	/// writes it. The declarations come from <see cref="DemosInfluenceRelationshipTypes"/>, the same table the link
	/// provider reads, so a declared type is always one the provider can store.
	/// </remarks>
	public sealed class DemosGraphRelationshipTypeDeclarationSource : IGraphRelationshipTypeDeclarationSource
	{
		/// <inheritdoc />
		public IReadOnlyList<GraphRelationshipTypeDeclaration> Declarations { get; } =
			DemosInfluenceRelationshipTypes.Entries.Select(entry => entry.Declaration).ToArray();
	}
}
