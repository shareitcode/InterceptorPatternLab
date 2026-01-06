using System.Reflection;
using Castle.DynamicProxy;

namespace InterceptorPatternLab.Infrastructure.Core.DependencyInjection.Castle;

internal static class CastleProxy
{
    internal static object CastleProxyFactory(Type serviceType, object implementation, IInterceptor[] interceptors)
    {
        ProxyGenerator generator = new();
        MethodInfo method = typeof(ProxyGenerator)
                            .GetMethods()
                            .First(m => m is
                                        {
                                            Name: nameof(ProxyGenerator.CreateInterfaceProxyWithTarget),
                                            IsGenericMethodDefinition: true
                                        }
                                        && m.GetParameters().Length == 2);

        MethodInfo generic = method.MakeGenericMethod(serviceType);
        object? proxy = generic.Invoke(generator, [implementation, interceptors]);
        return proxy!;
    }
}