namespace InterceptorPatternLab.Application.Repositories;

public interface UserRepository
{
    public LabResult GetUsersByName(string name);
}

internal sealed class InMemoryUserRepository : UserRepository
{
    public LabResult GetUsersByName(string name)
    {
        // Simulate fetching users from an in-memory data source
        var users = new List<string> { "Alice", "Bob", "Charlie", "TestName" };
        var matchedUsers = users.Where(u => u.Contains(name)).ToList();

        return matchedUsers.Any() ? LabResult.Success() : LabResult.Failure();
    }
}