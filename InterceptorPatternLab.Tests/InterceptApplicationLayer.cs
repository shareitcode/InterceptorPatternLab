using InterceptorPatternLab.Application;
using InterceptorPatternLab.Application.UseCases.SearchUsersByCriteria;
using InterceptorPatternLab.Infrastructure.Core.DependencyInjection;
using Microsoft.Extensions.DependencyInjection;

namespace InterceptorPatternLab.Tests;

[TestClass]
public sealed class InterceptApplicationLayer
{
    private readonly ServiceProvider ServiceProvider;

    public InterceptApplicationLayer()
    {
        ServiceCollection serviceCollection = new();
        serviceCollection.AddLabServices();
        ServiceProvider = serviceCollection.BuildServiceProvider();
    }

    [TestMethod]
    public void UseCaseWithRepositoryShouldBeIntercepted()
    {
        SearchUsersByCriteriaUseCaseCriteria criteria = new("TestName");
        var useCase = ServiceProvider.GetRequiredService<LabUseCase<SearchUsersByCriteriaUseCaseCriteria>>();

        LabResult result = useCase.Execute(criteria);

        Assert.IsTrue(result.IsSuccess);
    }
}