using CampusLink.Application;
using CampusLink.Domain;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CampusLink.Infrastructure;

public class UserService(AppDbContext db, UserManager<ApplicationUser> users) : IUserService
{
    public async Task<IReadOnlyList<UserSummary>> SearchAsync(string? term)
    {
        var query = db.Users.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(term))
        {
            var t = term.Trim();
            query = query.Where(u => u.FullName.Contains(t) || u.Email!.Contains(t));
        }

        var found = await query.OrderBy(u => u.FullName).Take(100).ToListAsync();
        var ids = found.Select(u => u.Id).ToList();

        var roles = await (from ur in db.UserRoles
                           join r in db.Roles on ur.RoleId equals r.Id
                           where ids.Contains(ur.UserId)
                           select new { ur.UserId, r.Name }).ToListAsync();
        var byUser = roles.ToLookup(x => x.UserId, x => x.Name);

        return found.Select(u => new UserSummary(
            u.Id, u.FullName, u.Email ?? "", string.Join(", ", byUser[u.Id]))).ToList();
    }

    public async Task<IReadOnlyList<string>> CreateAsync(NewUser input)
    {
        if (!AppRoles.All.Contains(input.Role))
            return ["Choose a valid role."];

        // One transaction, so a failed role assignment cannot leave a user without a role.
        await using var transaction = await db.Database.BeginTransactionAsync();

        var user = new ApplicationUser
        {
            FullName = input.FullName.Trim(),
            Email = input.Email.Trim(),
            UserName = input.Email.Trim()
        };

        var result = await users.CreateAsync(user, input.Password);
        if (result.Succeeded)
            result = await users.AddToRoleAsync(user, input.Role);

        if (!result.Succeeded)
            return result.Errors.Select(e => e.Description).ToList();

        await transaction.CommitAsync();
        return [];
    }
}
