using Castle.DynamicProxy;
using InterceptorPatternLab.Application.DependencyInjection;
using InterceptorPatternLab.Infrastructure.Core.DependencyInjection.Castle;
using Microsoft.Extensions.DependencyInjection;

namespace InterceptorPatternLab.Infrastructure.Core.DependencyInjection;

public static class LabBinder
{
    public static IServiceCollection AddLabServices(this IServiceCollection services)
    {
        IInterceptor[] interceptors = [new CastleLoggerInterceptor(), new CastleExceptionCatcherInterceptor()];
        services.AddApplication((service, implementation)
                                    => CastleProxy.CastleProxyFactory(service, implementation, interceptors));
        return services;
    }
}