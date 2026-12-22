using App.Modules.Demos.Application.Domains.Knowledge.Services.Implementations;
using App.Modules.Demos.Application.Domains.Knowledge.Structures.InTransit.Dtos;
using App.Modules.Demos.Application.Domains.Relationships.Services;
using App.Modules.Demos.Application.Domains.Relationships.Structures.InTransit.Dtos;
using App.Modules.Demos.Application.Domains.Reputations.Services;
using App.Modules.Demos.Application.Domains.Reputations.Structures.InTransit.Dtos;
using App.Modules.Sys.Infrastructure.Domains.AI.Chats.Models;
using App.Modules.Sys.Infrastructure.Domains.AI.Chats.Services;
using NSubstitute;

namespace Tests.Modules.Demos.Dynamic
{
	/// <summary>
	/// Characterizes the bounded Demos evidence boundary used by the Simple AI page.
	/// </summary>
	/// <remarks>
	/// The evidence is read through the Reputation Profile application service, which already hides every tag the caller may
	/// not see, so these tests only prove the packet is bounded, exact where it must be, and honest about a failure.
	/// </remarks>
	public sealed class DemosKnowledgeQuestionServiceTests
	{
		private static ReputationProfileTagSummaryDto Tag(string displayPath) =>
			new() { Id = Guid.NewGuid(), Title = displayPath, Path = displayPath, IsPublished = true };

		[Fact]
		public async Task MatchesGalileoAndPassesOnlyBoundedEvidenceToAi()
		{
			IReputationProfileApplicationService profiles = Substitute.For<IReputationProfileApplicationService>();
			IInfluenceApplicationService influences = Substitute.For<IInfluenceApplicationService>();
			IAIChatService ai = Substitute.For<IAIChatService>();
			AIChatRequest? capturedRequest = null;
			ai.PromptAsync(Arg.Do<AIChatRequest>(request => capturedRequest = request), Arg.Any<CancellationToken>())
				.Returns(Task.FromResult(new AIChatResponse(true, "Galileo was a discoverer.", "test")));
			profiles.Query().Returns(new[]
			{
				new ReputationProfileReadDto { Title = "Galileo Galilei", Description = "Astronomer", Tags = [Tag("Discoverers > Astronomers")] },
			}.AsQueryable());

			DemosKnowledgeQuestionService service = new(profiles, influences, ai);
			AIChatResponse response = await service.AskAsync("Galileo", "What do you know about Galileo?");

			Assert.True(response.Succeeded);
			Assert.NotNull(capturedRequest);
			Assert.Contains("Galileo Galilei", capturedRequest!.Prompt, StringComparison.Ordinal);
			Assert.Contains("Discoverers > Astronomers", capturedRequest.Prompt, StringComparison.Ordinal);
			Assert.Contains("Use only the evidence", capturedRequest.Prompt, StringComparison.Ordinal);
		}

		[Fact]
		public async Task ReturnsNoMatchWithoutCallingAi()
		{
			IReputationProfileApplicationService profiles = Substitute.For<IReputationProfileApplicationService>();
			IInfluenceApplicationService influences = Substitute.For<IInfluenceApplicationService>();
			IAIChatService ai = Substitute.For<IAIChatService>();
			profiles.Query().Returns(Array.Empty<ReputationProfileReadDto>().AsQueryable());

			DemosKnowledgeQuestionService service = new(profiles, influences, ai);
			AIChatResponse response = await service.AskAsync("Unknown subject", "What do you know?");

			Assert.False(response.Succeeded);
			Assert.Contains("No Reputation Profile", response.FailureReason, StringComparison.Ordinal);
			await ai.DidNotReceive().PromptAsync(Arg.Any<AIChatRequest>(), Arg.Any<CancellationToken>());
		}

		[Fact]
		public async Task CapsEvidencePacketBeforeProviderCall()
		{
			IReputationProfileApplicationService profiles = Substitute.For<IReputationProfileApplicationService>();
			IInfluenceApplicationService influences = Substitute.For<IInfluenceApplicationService>();
			IAIChatService ai = Substitute.For<IAIChatService>();
			AIChatRequest? capturedRequest = null;
			ai.PromptAsync(Arg.Do<AIChatRequest>(request => capturedRequest = request), Arg.Any<CancellationToken>())
				.Returns(Task.FromResult(new AIChatResponse(true, "bounded", "test")));
			profiles.Query().Returns(Enumerable.Range(1, 5)
				.Select(index => new ReputationProfileReadDto
				{
					Title = $"Galileo {index}",
					Description = new string('x', 5000),
				})
				.AsQueryable());

			DemosKnowledgeQuestionService service = new(profiles, influences, ai);
			AIChatResponse response = await service.AskAsync("Galileo", "Summarize the evidence.");

			Assert.True(response.Succeeded);
			Assert.NotNull(capturedRequest);
			Assert.True(capturedRequest!.Prompt.Length <= 12000 + 500);
		}

		[Fact]
		public async Task PreservesProviderFailureAsVisibleResult()
		{
			IReputationProfileApplicationService profiles = Substitute.For<IReputationProfileApplicationService>();
			IInfluenceApplicationService influences = Substitute.For<IInfluenceApplicationService>();
			IAIChatService ai = Substitute.For<IAIChatService>();
			ai.PromptAsync(Arg.Any<AIChatRequest>(), Arg.Any<CancellationToken>())
				.Returns(Task.FromResult(AIChatResponse.Failed("Provider unavailable.", "test")));
			profiles.Query().Returns(new[]
			{
				new ReputationProfileReadDto { Title = "Galileo Galilei" },
			}.AsQueryable());

			DemosKnowledgeQuestionService service = new(profiles, influences, ai);
			AIChatResponse response = await service.AskAsync("Galileo", "What do you know?");

			Assert.False(response.Succeeded);
			Assert.Equal("Provider unavailable.", response.FailureReason);
		}

		[Fact]
		public async Task ComputesCountsAndDirectionalInfluenceFacts()
		{
			Guid galileoId = Guid.NewGuid();
			Guid newtonId = Guid.NewGuid();
			IReputationProfileApplicationService profiles = Substitute.For<IReputationProfileApplicationService>();
			IInfluenceApplicationService influences = Substitute.For<IInfluenceApplicationService>();
			IAIChatService ai = Substitute.For<IAIChatService>();
			profiles.Query().Returns(new[]
			{
				new ReputationProfileReadDto { Id = galileoId, Title = "Galileo", Tags = [Tag("Discoverers"), Tag("Discoverers > Astronomers")] },
				new ReputationProfileReadDto { Id = newtonId, Title = "Newton", Tags = [Tag("Discoverers"), Tag("Creators")] },
			}.AsQueryable());
			influences.QueryByInfluencer(galileoId).Returns(new[]
			{
				new InfluenceReadDto { InfluencerProfileId = galileoId, InfluencedProfileId = newtonId },
			}.AsQueryable());
			influences.QueryByInfluenced(galileoId).Returns(Array.Empty<InfluenceReadDto>().AsQueryable());

			DemosKnowledgeQuestionService service = new(profiles, influences, ai);
			DemosKnowledgeFacts facts = await service.QueryFactsAsync("Galileo");

			Assert.Equal(2, facts.ProfileCount);
			// Two tags under Discoverers on one profile still count that profile once.
			Assert.Equal(2, facts.ProfilesByCollection["Discoverers"]);
			Assert.Equal(1, facts.ProfilesByCollection["Creators"]);
			Assert.False(facts.ProfilesByCollection.ContainsKey("Seekers"));
			Assert.Contains("Newton", facts.ConnectedPeople);
			Assert.Contains("Galileo -> Newton", facts.InfluenceEdges);
		}

		[Fact]
		public async Task RoutesStructuredNaturalLanguageQuestionThroughExactFacts()
		{
			IReputationProfileApplicationService profiles = Substitute.For<IReputationProfileApplicationService>();
			IInfluenceApplicationService influences = Substitute.For<IInfluenceApplicationService>();
			IAIChatService ai = Substitute.For<IAIChatService>();
			AIChatRequest? capturedRequest = null;
			ai.PromptAsync(Arg.Do<AIChatRequest>(request => capturedRequest = request), Arg.Any<CancellationToken>())
				.Returns(Task.FromResult(new AIChatResponse(true, "There are exact counts.", "test")));
			profiles.Query().Returns(new[] { new ReputationProfileReadDto { Title = "Galileo", Tags = [Tag("Discoverers")] } }.AsQueryable());
			influences.QueryByInfluencer(Arg.Any<Guid>()).Returns(Array.Empty<InfluenceReadDto>().AsQueryable());
			influences.QueryByInfluenced(Arg.Any<Guid>()).Returns(Array.Empty<InfluenceReadDto>().AsQueryable());

			DemosKnowledgeQuestionService service = new(profiles, influences, ai);
			AIChatResponse response = await service.AskAsync("Galileo", "How many Discoverers, Creators and Believers?");

			Assert.True(response.Succeeded);
			Assert.NotNull(capturedRequest);
			Assert.Contains("EXACT_COUNTS:", capturedRequest!.Prompt, StringComparison.Ordinal);
			Assert.Contains("Discoverers=1", capturedRequest.Prompt, StringComparison.Ordinal);
		}
	}
}
