using System.Text;
using System.Globalization;
using App.Modules.Demos.Application.Domains.Believers.Services;
using App.Modules.Demos.Application.Domains.Creators.Services;
using App.Modules.Demos.Application.Domains.Discoverers.Services;
using App.Modules.Demos.Application.Domains.Knowledge.Services;
using App.Modules.Demos.Application.Domains.Beliefs.Structures.InTransit.Dtos;
using App.Modules.Demos.Application.Domains.Creations.Structures.InTransit.Dtos;
using App.Modules.Demos.Application.Domains.Discoveries.Structures.InTransit.Dtos;
using App.Modules.Demos.Application.Domains.Knowledge.Structures.InTransit.Dtos;
using App.Modules.Demos.Application.Domains.Relationships.Services;
using App.Modules.Demos.Application.Domains.Relationships.Structures.InTransit.Dtos;
using App.Modules.Sys.Infrastructure.Domains.AI.Chats.Models;
using App.Modules.Sys.Infrastructure.Domains.AI.Chats.Services;
using Microsoft.EntityFrameworkCore;

namespace App.Modules.Demos.Application.Domains.Knowledge.Services.Implementations
{
	/// <summary>
	/// Builds a bounded Demos evidence packet before invoking the neutral AI service.
	/// </summary>
	/// <remarks>
	/// Discoverer, Creator and Believer application services own query visibility and
	/// projection; this coordinator owns only subject matching and evidence formatting.
	/// The provider sees a small, explicit packet and is instructed to say when evidence
	/// is insufficient. A generic database-search agent was rejected because it would
	/// turn prompt text into an authorization bypass.
	/// </remarks>
	public sealed class DemosKnowledgeQuestionService : IDemosKnowledgeQuestionService
	{
		private const int MaximumMatchesPerProfile = 5;
		private const int MaximumEvidenceCharacters = 12000;
		private readonly IDiscovererProfileApplicationService _discoverers;
		private readonly ICreatorProfileApplicationService _creators;
		private readonly IBelieverProfileApplicationService _believers;
		private readonly IInfluenceApplicationService _influences;
		private readonly IAIChatService _aiChatService;

		/// <summary>
		/// Initializes the bounded Demos knowledge coordinator.
		/// </summary>
		public DemosKnowledgeQuestionService(
			IDiscovererProfileApplicationService discoverers,
			ICreatorProfileApplicationService creators,
			IBelieverProfileApplicationService believers,
			IInfluenceApplicationService influences,
			IAIChatService aiChatService)
		{
			this._discoverers = discoverers ?? throw new ArgumentNullException(nameof(discoverers));
			this._creators = creators ?? throw new ArgumentNullException(nameof(creators));
			this._believers = believers ?? throw new ArgumentNullException(nameof(believers));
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
			List<DiscovererProfileReadDto> discoverers = await ToListAsyncSafe(
				this._discoverers.Query().Where(profile => profile.Title.Contains(pattern)), cancellationToken).ConfigureAwait(false);
			List<CreatorProfileReadDto> creators = await ToListAsyncSafe(
				this._creators.Query().Where(profile => profile.Title.Contains(pattern)), cancellationToken).ConfigureAwait(false);
			List<BelieverProfileReadDto> believers = await ToListAsyncSafe(
				this._believers.Query().Where(profile => profile.Title.Contains(pattern)), cancellationToken).ConfigureAwait(false);

			Dictionary<Guid, string> names = new Dictionary<Guid, string>();
			foreach (DiscovererProfileReadDto profile in discoverers)
			{
				names[profile.Id] = profile.Title;
			}
			foreach (CreatorProfileReadDto profile in creators)
			{
				names[profile.Id] = profile.Title;
			}
			foreach (BelieverProfileReadDto profile in believers)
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
				DiscovererProfileReadDto? discoverer = (await ToListAsyncSafe(
					this._discoverers.Query().Where(profile => profile.Id == id), cancellationToken).ConfigureAwait(false)).FirstOrDefault();
				CreatorProfileReadDto? creator = (await ToListAsyncSafe(
					this._creators.Query().Where(profile => profile.Id == id), cancellationToken).ConfigureAwait(false)).FirstOrDefault();
				BelieverProfileReadDto? believer = (await ToListAsyncSafe(
					this._believers.Query().Where(profile => profile.Id == id), cancellationToken).ConfigureAwait(false)).FirstOrDefault();
				connectedNames[id] = discoverer?.Title ?? creator?.Title ?? believer?.Title ?? id.ToString();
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

			return new DemosKnowledgeFacts
			{
				DiscovererCount = await CountAsync(this._discoverers.Query(), cancellationToken).ConfigureAwait(false),
				CreatorCount = await CountAsync(this._creators.Query(), cancellationToken).ConfigureAwait(false),
				BelieverCount = await CountAsync(this._believers.Query(), cancellationToken).ConfigureAwait(false),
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
			List<DiscovererProfileReadDto> discoverers = await ToListAsyncSafe(this._discoverers.Query()
				.Where(profile => profile.Title.Contains(subjectPattern))
				.Take(MaximumMatchesPerProfile), cancellationToken).ConfigureAwait(false);
			List<CreatorProfileReadDto> creators = await ToListAsyncSafe(this._creators.Query()
				.Where(profile => profile.Title.Contains(subjectPattern))
				.Take(MaximumMatchesPerProfile), cancellationToken).ConfigureAwait(false);
			List<BelieverProfileReadDto> believers = await ToListAsyncSafe(this._believers.Query()
				.Where(profile => profile.Title.Contains(subjectPattern))
				.Take(MaximumMatchesPerProfile), cancellationToken).ConfigureAwait(false);

			StringBuilder evidence = new StringBuilder();
			AppendDiscoverers(evidence, discoverers);
			AppendCreators(evidence, creators);
			AppendBelievers(evidence, believers);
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
					$"No Discoverer, Creator or Believer records matched '{subjectPattern}'.",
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

		private static void AppendDiscoverers(StringBuilder evidence, IEnumerable<DiscovererProfileReadDto> profiles)
		{
			foreach (DiscovererProfileReadDto profile in profiles)
			{
				evidence.AppendLine(CultureInfo.InvariantCulture, $"Discoverer: {profile.Title}; Description: {profile.Description}; Field: {profile.FieldOfStudy}; Nationality: {profile.Nationality}; Era: {profile.EraFrom}-{profile.EraTo}");
			}
		}

		private static void AppendCreators(StringBuilder evidence, IEnumerable<CreatorProfileReadDto> profiles)
		{
			foreach (CreatorProfileReadDto profile in profiles)
			{
				evidence.AppendLine(CultureInfo.InvariantCulture, $"Creator: {profile.Title}; Description: {profile.Description}; Nationality: {profile.Nationality}; Era: {profile.EraFrom}-{profile.EraTo}");
			}
		}

		private static void AppendBelievers(StringBuilder evidence, IEnumerable<BelieverProfileReadDto> profiles)
		{
			foreach (BelieverProfileReadDto profile in profiles)
			{
				evidence.AppendLine(CultureInfo.InvariantCulture, $"Believer: {profile.Title}; Description: {profile.Description}; Tradition: {profile.TraditionName}; Nationality: {profile.Nationality}; Era: {profile.EraFrom}-{profile.EraTo}");
			}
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
				$"EXACT_COUNTS: Discoverers={facts.DiscovererCount}; Creators={facts.CreatorCount}; Believers={facts.BelieverCount}");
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
