using System.Text;
using System.Globalization;
using App.Modules.Demos.Application.Domains.Knowledge.Services;
using App.Modules.Demos.Application.Domains.Knowledge.Structures.InTransit.Dtos;
using App.Modules.Demos.Application.Domains.Relationships.Services;
using App.Modules.Demos.Application.Domains.Relationships.Structures.InTransit.Dtos;
using App.Modules.Demos.Application.Domains.Reputations.Services;
using App.Modules.Demos.Application.Domains.Reputations.Structures.InTransit.Dtos;
using App.Modules.Demos.Shared.Domains.Reputations.Constants;
using App.Modules.Sys.Infrastructure.Domains.AI.Chats.Models;
using App.Modules.Sys.Infrastructure.Domains.AI.Chats.Services;
using Microsoft.EntityFrameworkCore;

namespace App.Modules.Demos.Application.Domains.Knowledge.Services.Implementations
{
	/// <summary>
	/// Builds a bounded Demos evidence packet before invoking the neutral AI service.
	/// </summary>
	/// <remarks>
	/// The Reputation Profile application service owns query visibility and projection (a private tag a caller may not
	/// see is never in a profile's tag list, so it never reaches the packet); this coordinator owns only subject matching
	/// and evidence formatting. The provider sees a small, explicit packet and is instructed to say when evidence is
	/// insufficient. A generic database-search agent was rejected because it would turn prompt text into an authorization
	/// bypass.
	/// </remarks>
	public sealed class DemosKnowledgeQuestionService : IDemosKnowledgeQuestionService
	{
		private const int MaximumMatchesPerProfile = 5;
		private const int MaximumEvidenceCharacters = 12000;
		private readonly IReputationProfileApplicationService _profiles;
		private readonly IInfluenceApplicationService _influences;
		private readonly IAIChatService _aiChatService;

		/// <summary>
		/// Initializes the bounded Demos knowledge coordinator.
		/// </summary>
		public DemosKnowledgeQuestionService(
			IReputationProfileApplicationService profiles,
			IInfluenceApplicationService influences,
			IAIChatService aiChatService)
		{
			this._profiles = profiles ?? throw new ArgumentNullException(nameof(profiles));
			this._influences = influences ?? throw new ArgumentNullException(nameof(influences));
			this._aiChatService = aiChatService ?? throw new ArgumentNullException(nameof(aiChatService));
		}

		/// <inheritdoc />
		public async Task<DemosKnowledgeFacts> QueryFactsAsync(
			string subject,
			CancellationToken cancellationToken = default)
		{
			ArgumentException.ThrowIfNullOrWhiteSpace(subject);
			string pattern = subject.Trim();
			List<ReputationProfileReadDto> matches = await ToListAsyncSafe(
				this._profiles.Query().Where(profile => profile.Title.Contains(pattern)), cancellationToken).ConfigureAwait(false);

			Dictionary<Guid, string> names = new Dictionary<Guid, string>();
			foreach (ReputationProfileReadDto profile in matches)
			{
				names[profile.Id] = profile.Title;
			}

			List<InfluenceReadDto> edges = new List<InfluenceReadDto>();
			foreach (Guid profileId in names.Keys)
			{
				edges.AddRange(await ToListAsyncSafe(this._influences.QueryByInfluencer(profileId), cancellationToken).ConfigureAwait(false));
				edges.AddRange(await ToListAsyncSafe(this._influences.QueryByInfluenced(profileId), cancellationToken).ConfigureAwait(false));
			}

			HashSet<Guid> connectedIds = edges
				.SelectMany(edge => new[] { edge.InfluencerProfileId, edge.InfluencedProfileId })
				.Where(id => !names.ContainsKey(id))
				.ToHashSet();
			Dictionary<Guid, string> connectedNames = new Dictionary<Guid, string>();
			foreach (Guid id in connectedIds)
			{
				ReputationProfileReadDto? connected = (await ToListAsyncSafe(
					this._profiles.Query().Where(profile => profile.Id == id), cancellationToken).ConfigureAwait(false)).FirstOrDefault();
				connectedNames[id] = connected?.Title ?? id.ToString();
			}

			List<string> influenceEdges = edges.Select(edge =>
			{
				string from = names.TryGetValue(edge.InfluencerProfileId, out string? fromName)
					? fromName
					: connectedNames.GetValueOrDefault(edge.InfluencerProfileId, edge.InfluencerProfileId.ToString());
				string to = names.TryGetValue(edge.InfluencedProfileId, out string? toName)
					? toName
					: connectedNames.GetValueOrDefault(edge.InfluencedProfileId, edge.InfluencedProfileId.ToString());
				return $"{from} -> {to}";
			}).Distinct(StringComparer.Ordinal).OrderBy(value => value, StringComparer.OrdinalIgnoreCase).ToList();

			// Exact counts are over every profile the caller may see, grouped by the top tag each visible tag sits under.
			List<ReputationProfileReadDto> everyone = await ToListAsyncSafe(this._profiles.Query(), cancellationToken).ConfigureAwait(false);
			Dictionary<string, int> byCollection = everyone
				.SelectMany(profile => profile.Tags.Select(tag => TopTagTitle(tag.Path)).Distinct(StringComparer.OrdinalIgnoreCase))
				.GroupBy(title => title, StringComparer.OrdinalIgnoreCase)
				.ToDictionary(group => group.Key, group => group.Count(), StringComparer.OrdinalIgnoreCase);

			return new DemosKnowledgeFacts
			{
				ProfileCount = everyone.Count,
				ProfilesByCollection = byCollection,
				ConnectedPeople = connectedNames.Values.Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(value => value, StringComparer.OrdinalIgnoreCase).ToList(),
				InfluenceEdges = influenceEdges,
			};
		}

		/// <inheritdoc />
		public async Task<AIChatResponse> AskAsync(
			string subject,
			string question,
			CancellationToken cancellationToken = default)
		{
			ArgumentException.ThrowIfNullOrWhiteSpace(subject);
			ArgumentException.ThrowIfNullOrWhiteSpace(question);

			string subjectPattern = subject.Trim();
			List<ReputationProfileReadDto> matches = await ToListAsyncSafe(this._profiles.Query()
				.Where(profile => profile.Title.Contains(subjectPattern))
				.Take(MaximumMatchesPerProfile), cancellationToken).ConfigureAwait(false);

			StringBuilder evidence = new StringBuilder();
			AppendProfiles(evidence, matches);
			if (IsStructuredQuestion(question))
			{
				DemosKnowledgeFacts facts = await this.QueryFactsAsync(subjectPattern, cancellationToken).ConfigureAwait(false);
				AppendStructuredFacts(evidence, facts);
			}
			string evidenceText = evidence.ToString();
			if (evidenceText.Length > MaximumEvidenceCharacters)
			{
				evidenceText = evidenceText[..MaximumEvidenceCharacters];
			}

			if (string.IsNullOrWhiteSpace(evidenceText))
			{
				return AIChatResponse.Failed(
					$"No Reputation Profile records matched '{subjectPattern}'.",
					"DemosKnowledge");
			}

			string prompt =
				"You answer questions about the BASE Demos knowledge profiles. " +
				"Use only the evidence between EVIDENCE markers. " +
				"Do not invent facts, do not claim to have searched other data, and " +
				"say that the evidence is insufficient when it does not answer the question. " +
				$"Question: {question.Trim()}\nEVIDENCE:\n{evidenceText}\nEND EVIDENCE";
			return await this._aiChatService.PromptAsync(
				new AIChatRequest(prompt),
				cancellationToken).ConfigureAwait(false);
		}

		// The tags written here are the ones the caller's own read already allowed, so evidence never carries a private tag.
		private static void AppendProfiles(StringBuilder evidence, IEnumerable<ReputationProfileReadDto> profiles)
		{
			foreach (ReputationProfileReadDto profile in profiles)
			{
				string tags = string.Join(", ", profile.Tags.Select(tag => tag.Path));
				evidence.AppendLine(CultureInfo.InvariantCulture, $"Profile: {profile.Title}; Description: {profile.Description}; Tags: {tags}; Nationality: {profile.Nationality}; Era: {profile.EraFrom}-{profile.EraTo}");
			}
		}

		// The first title of a display path such as "Seekers > Believers" is the collection it belongs to.
		private static string TopTagTitle(string displayPath)
		{
			int separator = displayPath.IndexOf(ReputationTagConstants.DisplayPathSeparator, StringComparison.Ordinal);
			return separator < 0 ? displayPath : displayPath[..separator];
		}

		private static bool IsStructuredQuestion(string question)
		{
			return question.Contains("how many", StringComparison.OrdinalIgnoreCase)
				|| question.Contains("connected", StringComparison.OrdinalIgnoreCase)
				|| question.Contains("inspired", StringComparison.OrdinalIgnoreCase)
				|| question.Contains("influence", StringComparison.OrdinalIgnoreCase);
		}

		private static void AppendStructuredFacts(StringBuilder evidence, DemosKnowledgeFacts facts)
		{
			evidence.AppendLine(CultureInfo.InvariantCulture,
				$"EXACT_COUNTS: Profiles={facts.ProfileCount}; {string.Join("; ", facts.ProfilesByCollection.OrderBy(pair => pair.Key, StringComparer.OrdinalIgnoreCase).Select(pair => $"{pair.Key}={pair.Value}"))}");
			evidence.AppendLine(CultureInfo.InvariantCulture, $"CONNECTED_PEOPLE_ALPHABETICAL: {string.Join(", ", facts.ConnectedPeople)}");
			evidence.AppendLine(CultureInfo.InvariantCulture, $"DIRECTIONAL_INFLUENCE_EDGES: {string.Join("; ", facts.InfluenceEdges)}");
		}

		private static Task<List<T>> ToListAsyncSafe<T>(IQueryable<T> query, CancellationToken cancellationToken)
		{
			return query.Provider is Microsoft.EntityFrameworkCore.Query.IAsyncQueryProvider
				? EntityFrameworkQueryableExtensions.ToListAsync(query, cancellationToken)
				: Task.FromResult(query.ToList());
		}

		private static Task<int> CountAsync<T>(IQueryable<T> query, CancellationToken cancellationToken)
		{
			return query.Provider is Microsoft.EntityFrameworkCore.Query.IAsyncQueryProvider
				? EntityFrameworkQueryableExtensions.CountAsync(query, cancellationToken)
				: Task.FromResult(query.Count());
		}
	}
}
