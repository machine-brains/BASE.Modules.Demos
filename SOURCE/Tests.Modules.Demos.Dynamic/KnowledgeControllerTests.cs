using App.Modules.Demos.Application.Domains.Knowledge.Services;
using App.Modules.Demos.Interfaces.API.REST.Domains.V1.Knowledge;
using Microsoft.AspNetCore.Hosting;
using NSubstitute;

namespace Tests.Modules.Demos.Dynamic
{
	/// <summary>
	/// Verifies the authz workaround cannot expose the global demo endpoint outside Development.
	/// </summary>
	public sealed class KnowledgeControllerTests
	{
		[Fact]
		public async Task ReturnsNotFoundOutsideDevelopment()
		{
			IDemosKnowledgeQuestionService service = Substitute.For<IDemosKnowledgeQuestionService>();
			IWebHostEnvironment environment = Substitute.For<IWebHostEnvironment>();
			environment.EnvironmentName.Returns("Production");
			KnowledgeController controller = new KnowledgeController(service, environment);

			Microsoft.AspNetCore.Mvc.ActionResult<object> result =
				await controller.Ask(new App.Modules.Demos.Application.Domains.Knowledge.Structures.InTransit.Dtos.DemosKnowledgeQuestionRequest
				{
					Subject = "Galileo",
					Question = "What do you know?",
				});

			Assert.IsType<Microsoft.AspNetCore.Mvc.NotFoundResult>(result.Result);
			await service.DidNotReceive().AskAsync(
				Arg.Any<string>(),
				Arg.Any<string>(),
				Arg.Any<CancellationToken>());
		}
	}
}
