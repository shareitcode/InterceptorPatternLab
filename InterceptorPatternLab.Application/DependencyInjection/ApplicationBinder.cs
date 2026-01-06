using InterceptorPatternLab.Application.Repositories;
using InterceptorPatternLab.Application.UseCases.SearchUsersByCriteria;
using InterceptorPatternLab.Core;
using Microsoft.Extensions.DependencyInjection;

namespace InterceptorPatternLab.Application.DependencyInjection;

public static class ApplicationBinder
{
    private static (Type, Type)[] Registrations =
    [
        (typeof(LabUseCase<SearchUsersByCriteriaUseCaseCriteria>), typeof(SearchUsersByCriteriaUseCase)),
        (typeof(UserRepository), typeof(InMemoryUserRepository))
    ];

    public static IServiceCollection AddApplication(this IServiceCollection services,
                                                    Func<Type, object, object> interceptor)
    {
        return services.AddTransient(Registrations, interceptor);
    }
}