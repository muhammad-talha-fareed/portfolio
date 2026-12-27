using System.ComponentModel.DataAnnotations;
using CampusLink.Application;

namespace CampusLink.Web.Models;

public class LoginModel
{
    [Required, EmailAddress]
    public string Email { get; set; } = "";

    [Required, DataType(DataType.Password)]
    public string Password { get; set; } = "";

    public bool RememberMe { get; set; }
}

public class CreateUserModel
{
    [Required, StringLength(100), Display(Name = "Full name")]
    public string FullName { get; set; } = "";

    [Required, EmailAddress, StringLength(256)]
    public string Email { get; set; } = "";

    [Required, StringLength(100, MinimumLength = 8), DataType(DataType.Password)]
    public string Password { get; set; } = "";

    [Required]
    public string Role { get; set; } = "";
}

public class UsersPageModel
{
    public string? Search { get; set; }
    public IReadOnlyList<UserSummary> Users { get; set; } = [];
    public CreateUserModel NewUser { get; set; } = new();
}
