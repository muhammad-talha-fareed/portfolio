namespace CampusLink.Application;

public record UserSummary(string Id, string FullName, string Email, string Roles);

public record NewUser(string FullName, string Email, string Password, string Role);

public interface IUserService
{
    Task<IReadOnlyList<UserSummary>> SearchAsync(string? term);

    /// <summary>Returns an empty list on success, otherwise the error messages.</summary>
    Task<IReadOnlyList<string>> CreateAsync(NewUser user);
}
