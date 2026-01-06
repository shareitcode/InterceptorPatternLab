using Castle.DynamicProxy;
using InterceptorPatternLab.Core;

namespace InterceptorPatternLab.Infrastructure.Core.DependencyInjection.Castle;

internal sealed class CastleLoggerInterceptor : LabLoggerInterceptor, IInterceptor
{
    public void Intercept(IInvocation invocation)
    {
        LabIntercept(invocation.Proceed, invocation.TargetType ?? throw new ArgumentNullException(nameof(invocation)));
    }
}
internal sealed class CastleExceptionCatcherInterceptor : LabExceptionCatcherInterceptor, IInterceptor
{
    public void Intercept(IInvocation invocation)
    {
        LabIntercept(invocation.Proceed, invocation.TargetType ?? throw new ArgumentNullException(nameof(invocation)));
    }
}