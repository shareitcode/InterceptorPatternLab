namespace InterceptorPatternLab.Core;

public abstract class LabLoggerInterceptor
{    
    protected static void LabIntercept(Action targetToIntercept, Type invocationTargetType)
    {
        Console.WriteLine($"Start {invocationTargetType.Name}");
        targetToIntercept.Invoke();
        Console.WriteLine($"End {invocationTargetType.Name}");
    }
}
public abstract class LabExceptionCatcherInterceptor
{    
    protected static void LabIntercept(Action targetToIntercept, Type invocationTargetType)
    {
        try
        {
            Console.WriteLine($"Start {invocationTargetType.Name}");
            targetToIntercept.Invoke();
            Console.WriteLine($"End {invocationTargetType.Name}");
        }
        catch (Exception exception)
        {
            Console.WriteLine($"Exception {invocationTargetType.Name} : {exception.Message}");
        }
        finally
        {
            Console.WriteLine($"Finally {invocationTargetType.Name}");
        }
    }
}