using App.Modules.Demos.Domain.Domains.Influences.Structures.Enums;
using App.Modules.Sys.Substrate.Domains.Graphs.Models;
using App.Modules.Sys.Substrate.Domains.Indexes;

namespace App.Modules.Demos.Application.Domains.Relationships.Services.Implementations
{
	/// <summary>The relationship types Demos can store as an influence, and how each maps to an <see cref="InfluenceType"/>.</summary>
	/// <remarks>
	/// <para>
	/// Objective: one table that both declares Demos' types into the neutral Sys vocabulary
	/// (<see cref="DemosGraphRelationshipTypeDeclarationSource"/>) and turns a chosen type back into the
	/// <see cref="InfluenceType"/> an influence row stores (<see cref="DemosGraphLinkProvider"/>), so the two cannot drift.
	/// </para>
	/// <para>
	/// Every type here is allowed between the three Demos profile kinds, in either direction: an influence reads
	/// "influencer to influenced". The Sys Default type maps to <see cref="InfluenceType.Unspecified"/>.
	/// </para>
	/// </remarks>
	public static class DemosInfluenceRelationshipTypes
	{
		/// <summary>The record-type key of a Discoverer profile.</summary>
		public const string DiscovererKind = "dataSource!demos.discoverer-profile@1.0";

		/// <summary>The record-type key of a Creator profile.</summary>
		public const string CreatorKind = "dataSource!demos.creator-profile@1.0";

		/// <summary>The record-type key of a Believer profile.</summary>
		public const string BelieverKind = "dataSource!demos.believer-profile@1.0";

		/// <summary>The three profile kinds an influence may join.</summary>
		public static IReadOnlyList<string> ProfileKinds { get; } = [DiscovererKind, CreatorKind, BelieverKind];

		/// <summary>Gets the declared types, each with the influence type it stores.</summary>
		public static IReadOnlyList<(GraphRelationshipTypeDeclaration Declaration, InfluenceType InfluenceType)> Entries { get; } =
		[
			Entry("direct-influence", "Direct influence", "Influence through mentorship, collaboration or immediate contact.", InfluenceType.Direct),
			Entry("indirect-influence", "Indirect influence", "Influence through works, writings or cultural legacy rather than personal contact.", InfluenceType.Indirect),
			Entry("intellectual-influence", "Intellectual influence", "Influence through ideas, theories or intellectual frameworks.", InfluenceType.Intellectual),
			Entry("spiritual-influence", "Spiritual influence", "Influence through religious thought, mysticism or faith traditions.", InfluenceType.Spiritual),
			Entry("artistic-influence", "Artistic influence", "Influence through creative expression in the visual, literary or performing arts.", InfluenceType.Artistic),
			Entry("scientific-influence", "Scientific influence", "Influence through empirical discovery, experiment or technological innovation.", InfluenceType.Scientific),
			Entry("philosophical-influence", "Philosophical influence", "Influence through systems of thought, ethics, logic or metaphysics.", InfluenceType.Philosophical),
		];

		/// <summary>Gets the influence type a relationship type key stores, or <see langword="null"/> when Demos does not declare it.</summary>
		/// <param name="typeKey">The relationship type key; the Sys Default type maps to <see cref="InfluenceType.Unspecified"/>.</param>
		public static InfluenceType? InfluenceTypeFor(string typeKey)
		{
			if (string.Equals(typeKey, GraphRelationshipTypeKeys.Default, StringComparison.Ordinal))
			{
				return InfluenceType.Unspecified;
			}

			foreach ((GraphRelationshipTypeDeclaration declaration, InfluenceType influenceType) in Entries)
			{
				if (string.Equals(declaration.Key, typeKey, StringComparison.Ordinal))
				{
					return influenceType;
				}
			}

			return null;
		}

		/// <summary>Gets the relationship type key a stored influence type reads as; the Default type when none matches.</summary>
		/// <param name="influenceType">The stored influence type.</param>
		public static string TypeKeyFor(InfluenceType influenceType)
		{
			foreach ((GraphRelationshipTypeDeclaration declaration, InfluenceType candidate) in Entries)
			{
				if (candidate == influenceType)
				{
					return declaration.Key;
				}
			}

			return GraphRelationshipTypeKeys.Default;
		}

		/// <summary>Gets the relationship type key a stored influence type id reads as; the Default type when it matches none.</summary>
		/// <param name="influenceTypeId">The stored <c>InfluenceTypeId</c>, a deterministic id from an <see cref="InfluenceType"/>.</param>
		public static string TypeKeyForInfluenceTypeId(Guid influenceTypeId)
		{
			foreach ((GraphRelationshipTypeDeclaration declaration, InfluenceType influenceType) in Entries)
			{
				if (DeterministicGuid.FromEnum(influenceType) == influenceTypeId)
				{
					return declaration.Key;
				}
			}

			return GraphRelationshipTypeKeys.Default;
		}

		private static (GraphRelationshipTypeDeclaration Declaration, InfluenceType InfluenceType) Entry(
			string key,
			string title,
			string description,
			InfluenceType influenceType)
		{
			List<GraphKindPair> pairs = [];
			foreach (string source in ProfileKinds)
			{
				foreach (string target in ProfileKinds)
				{
					pairs.Add(new GraphKindPair(source, target));
				}
			}

			return (
				new GraphRelationshipTypeDeclaration { Key = key, Title = title, Description = description, IsSymmetric = false, Pairs = pairs },
				influenceType);
		}
	}
}
