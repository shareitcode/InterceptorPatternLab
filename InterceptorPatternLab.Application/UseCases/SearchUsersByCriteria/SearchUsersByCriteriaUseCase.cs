using InterceptorPatternLab.Application.Repositories;

namespace InterceptorPatternLab.Application.UseCases.SearchUsersByCriteria;

public record SearchUsersByCriteriaUseCaseCriteria(string Name) : LabUseCaseRequest;

internal sealed class SearchUsersByCriteriaUseCase(UserRepository UserRepository) : LabUseCase<SearchUsersByCriteriaUseCaseCriteria>
{
    public LabResult Execute(SearchUsersByCriteriaUseCaseCriteria request)
    {
        return UserRepository.GetUsersByName(request.Name);
    }
}