using Microsoft.Extensions.DependencyInjection;

namespace InterceptorPatternLab.Core;

public static class LabServices
{
    public static IServiceCollection AddTransient(this IServiceCollection services,
                                                  (Type service, Type implementation)[] registrations,
                                                  Func<Type, object, object> interceptor)
    {
        foreach ((Type service, Type implementation) in registrations)
        {
            services.AddTransient(implementation);
            services.AddTransient(service,
                                  sp =>
                                  {
                                      object implInstance = sp.GetRequiredService(implementation);
                                      object proxy = interceptor(service, implInstance);
                                      return proxy;
                                  });
        }

        return services;
    }
}