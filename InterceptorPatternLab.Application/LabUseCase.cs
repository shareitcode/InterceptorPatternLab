namespace InterceptorPatternLab.Application;

public interface LabUseCaseRequest;

public interface LabUseCase<UseCaseRequest> where UseCaseRequest : LabUseCaseRequest
{
    public LabResult Execute(UseCaseRequest request);
}

public sealed class LabResult
{
    public readonly bool IsSuccess;
    
    private LabResult(bool isSuccess) { IsSuccess = isSuccess; }

    public static LabResult Success() => new(true);
    public static LabResult Failure() => new(false);
}