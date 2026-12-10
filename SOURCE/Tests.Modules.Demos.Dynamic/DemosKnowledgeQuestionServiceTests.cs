using App.Modules.Demos.Application.Domains.Beliefs.Structures.InTransit.Dtos;
using App.Modules.Demos.Application.Domains.Believers.Services;
using App.Modules.Demos.Application.Domains.Creators.Services;
using App.Modules.Demos.Application.Domains.Creations.Structures.InTransit.Dtos;
using App.Modules.Demos.Application.Domains.Discoverers.Services;
using App.Modules.Demos.Application.Domains.Discoveries.Structures.InTransit.Dtos;
using App.Modules.Demos.Application.Domains.Knowledge.Services.Implementations;
using App.Modules.Demos.Application.Domains.Knowledge.Structures.InTransit.Dtos;
using App.Modules.Demos.Application.Domains.Relationships.Services;
using App.Modules.Demos.Application.Domains.Relationships.Structures.InTransit.Dtos;
using App.Modules.Sys.Infrastructure.Domains.AI.Chats.Models;
using App.Modules.Sys.Infrastructure.Domains.AI.Chats.Services;
using NSubstitute;

namespace Tests.Modules.Demos.Dynamic
{
	/// <summary>
	/// Characterizes the bounded Demos evidence boundary used by the Simple AI page.
	/// </summary>
	public sealed class DemosKnowledgeQuestionServiceTests
	{
		[Fact]
		public async Task MatchesGalileoAndPassesOnlyBoundedEvidenceToAi()
		{
			IDiscovererProfileApplicationService discoverers = Substitute.For<IDiscovererProfileApplicationService>();
			ICreatorProfileApplicationService creators = Substitute.For<ICreatorProfileApplicationService>();
			IBelieverProfileApplicationService believers = Substitute.For<IBelieverProfileApplicationService>();
			IInfluenceApplicationService influences = Substitute.For<IInfluenceApplicationService>();
			IAIChatService ai = Substitute.For<IAIChatService>();
			AIChatRequest? capturedRequest = null;
			ai.PromptAsync(Arg.Do<AIChatRequest>(request => capturedRequest = request), Arg.Any<CancellationToken>())
				.Returns(Task.FromResult(new AIChatResponse(true, "Galileo was a discoverer.", "test")));
			discoverers.Query().Returns(new[]
			{
				new DiscovererProfileReadDto { Title = "Galileo Galilei", Description = "Astronomer" },
			}.AsQueryable());
			creators.Query().Returns(Array.Empty<CreatorProfileReadDto>().AsQueryable());
			believers.Query().Returns(Array.Empty<BelieverProfileReadDto>().AsQueryable());

			DemosKnowledgeQuestionService service = new(discoverers, creators, believers, influences, ai);
			AIChatResponse response = await service.AskAsync("Galileo", "What do you know about Galileo?");

			Assert.True(response.Succeeded);
			Assert.NotNull(capturedRequest);
			Assert.Contains("Galileo Galilei", capturedRequest!.Prompt, StringComparison.Ordinal);
			Assert.Contains("Use only the evidence", capturedRequest.Prompt, StringComparison.Ordinal);
		}

		[Fact]
		public async Task ReturnsNoMatchWithoutCallingAi()
		{
			IDiscovererProfileApplicationService discoverers = Substitute.For<IDiscovererProfileApplicationService>();
			ICreatorProfileApplicationService creators = Substitute.For<ICreatorProfileApplicationService>();
			IBelieverProfileApplicationService believers = Substitute.For<IBelieverProfileApplicationService>();
			IInfluenceApplicationService influences = Substitute.For<IInfluenceApplicationService>();
			IAIChatService ai = Substitute.For<IAIChatService>();
			discoverers.Query().Returns(Array.Empty<DiscovererProfileReadDto>().AsQueryable());
			creators.Query().Returns(Array.Empty<CreatorProfileReadDto>().AsQueryable());
			believers.Query().Returns(Array.Empty<BelieverProfileReadDto>().AsQueryable());

			DemosKnowledgeQuestionService service = new(discoverers, creators, believers, influences, ai);
			AIChatResponse response = await service.AskAsync("Unknown subject", "What do you know?");

			Assert.False(response.Succeeded);
			Assert.Contains("No Discoverer", response.FailureReason, StringComparison.Ordinal);
			await ai.DidNotReceive().PromptAsync(Arg.Any<AIChatRequest>(), Arg.Any<CancellationToken>());
		}

		[Fact]
		public async Task CapsEvidencePacketBeforeProviderCall()
		{
			IDiscovererProfileApplicationService discoverers = Substitute.For<IDiscovererProfileApplicationService>();
			ICreatorProfileApplicationService creators = Substitute.For<ICreatorProfileApplicationService>();
			IBelieverProfileApplicationService believers = Substitute.For<IBelieverProfileApplicationService>();
			IInfluenceApplicationService influences = Substitute.For<IInfluenceApplicationService>();
			IAIChatService ai = Substitute.For<IAIChatService>();
			AIChatRequest? capturedRequest = null;
			ai.PromptAsync(Arg.Do<AIChatRequest>(request => capturedRequest = request), Arg.Any<CancellationToken>())
				.Returns(Task.FromResult(new AIChatResponse(true, "bounded", "test")));
			discoverers.Query().Returns(Enumerable.Range(1, 5)
				.Select(index => new DiscovererProfileReadDto
				{
					Title = $"Galileo {index}",
					Description = new string('x', 5000),
				})
				.AsQueryable());
			creators.Query().Returns(Array.Empty<CreatorProfileReadDto>().AsQueryable());
			believers.Query().Returns(Array.Empty<BelieverProfileReadDto>().AsQueryable());

			DemosKnowledgeQuestionService service = new(discoverers, creators, believers, influences, ai);
			AIChatResponse response = await service.AskAsync("Galileo", "Summarize the evidence.");

			Assert.True(response.Succeeded);
			Assert.NotNull(capturedRequest);
			Assert.True(capturedRequest!.Prompt.Length <= 12000 + 500);
		}

		[Fact]
		public async Task PreservesProviderFailureAsVisibleResult()
		{
			IDiscovererProfileApplicationService discoverers = Substitute.For<IDiscovererProfileApplicationService>();
			ICreatorProfileApplicationService creators = Substitute.For<ICreatorProfileApplicationService>();
			IBelieverProfileApplicationService believers = Substitute.For<IBelieverProfileApplicationService>();
			IInfluenceApplicationService influences = Substitute.For<IInfluenceApplicationService>();
			IAIChatService ai = Substitute.For<IAIChatService>();
			ai.PromptAsync(Arg.Any<AIChatRequest>(), Arg.Any<CancellationToken>())
				.Returns(Task.FromResult(AIChatResponse.Failed("Provider unavailable.", "test")));
			discoverers.Query().Returns(new[]
			{
				new DiscovererProfileReadDto { Title = "Galileo Galilei" },
			}.AsQueryable());
			creators.Query().Returns(Array.Empty<CreatorProfileReadDto>().AsQueryable());
			believers.Query().Returns(Array.Empty<BelieverProfileReadDto>().AsQueryable());

			DemosKnowledgeQuestionService service = new(discoverers, creators, believers, influences, ai);
			AIChatResponse response = await service.AskAsync("Galileo", "What do you know?");

			Assert.False(response.Succeeded);
			Assert.Equal("Provider unavailable.", response.FailureReason);
		}

		[Fact]
		public async Task ComputesCountsAndDirectionalInfluenceFacts()
		{
			Guid galileoId = Guid.NewGuid();
			Guid newtonId = Guid.NewGuid();
			IDiscovererProfileApplicationService discoverers = Substitute.For<IDiscovererProfileApplicationService>();
			ICreatorProfileApplicationService creators = Substitute.For<ICreatorProfileApplicationService>();
			IBelieverProfileApplicationService believers = Substitute.For<IBelieverProfileApplicationService>();
			IInfluenceApplicationService influences = Substitute.For<IInfluenceApplicationService>();
			IAIChatService ai = Substitute.For<IAIChatService>();
			discoverers.Query().Returns(new[] { new DiscovererProfileReadDto { Id = galileoId, Title = "Galileo" } }.AsQueryable());
			creators.Query().Returns(new[] { new CreatorProfileReadDto { Id = newtonId, Title = "Newton" } }.AsQueryable());
			believers.Query().Returns(Array.Empty<BelieverProfileReadDto>().AsQueryable());
			influences.QueryByInfluencer(galileoId).Returns(new[]
			{
				new InfluenceReadDto { InfluencerProfileId = galileoId, InfluencedProfileId = newtonId },
			}.AsQueryable());
			influences.QueryByInfluenced(galileoId).Returns(Array.Empty<InfluenceReadDto>().AsQueryable());

			DemosKnowledgeQuestionService service = new(discoverers, creators, believers, influences, ai);
			DemosKnowledgeFacts facts = await service.QueryFactsAsync("Galileo");

			Assert.Equal(1, facts.DiscovererCount);
			Assert.Equal(1, facts.CreatorCount);
			Assert.Equal(0, facts.BelieverCount);
			Assert.Contains("Newton", facts.ConnectedPeople);
			Assert.Contains("Galileo -> Newton", facts.InfluenceEdges);
		}

		[Fact]
		public async Task RoutesStructuredNaturalLanguageQuestionThroughExactFacts()
		{
			IDiscovererProfileApplicationService discoverers = Substitute.For<IDiscovererProfileApplicationService>();
			ICreatorProfileApplicationService creators = Substitute.For<ICreatorProfileApplicationService>();
			IBelieverProfileApplicationService believers = Substitute.For<IBelieverProfileApplicationService>();
			IInfluenceApplicationService influences = Substitute.For<IInfluenceApplicationService>();
			IAIChatService ai = Substitute.For<IAIChatService>();
			AIChatRequest? capturedRequest = null;
			ai.PromptAsync(Arg.Do<AIChatRequest>(request => capturedRequest = request), Arg.Any<CancellationToken>())
				.Returns(Task.FromResult(new AIChatResponse(true, "There are exact counts.", "test")));
			discoverers.Query().Returns(new[] { new DiscovererProfileReadDto { Title = "Galileo" } }.AsQueryable());
			creators.Query().Returns(Array.Empty<CreatorProfileReadDto>().AsQueryable());
			believers.Query().Returns(Array.Empty<BelieverProfileReadDto>().AsQueryable());
			influences.QueryByInfluencer(Arg.Any<Guid>()).Returns(Array.Empty<InfluenceReadDto>().AsQueryable());
			influences.QueryByInfluenced(Arg.Any<Guid>()).Returns(Array.Empty<InfluenceReadDto>().AsQueryable());

			DemosKnowledgeQuestionService service = new(discoverers, creators, believers, influences, ai);
			AIChatResponse response = await service.AskAsync("Galileo", "How many Discoverers, Creators and Believers?");

			Assert.True(response.Succeeded);
			Assert.NotNull(capturedRequest);
			Assert.Contains("EXACT_COUNTS:", capturedRequest!.Prompt, StringComparison.Ordinal);
		}
	}
}
