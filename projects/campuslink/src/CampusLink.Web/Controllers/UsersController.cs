using CampusLink.Application;
using CampusLink.Domain;
using CampusLink.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CampusLink.Web.Controllers;

[Authorize(Roles = AppRoles.Admin)]
public class UsersController(IUserService users) : Controller
{
    public async Task<IActionResult> Index(string? search) =>
        View(new UsersPageModel { Search = search, Users = await users.SearchAsync(search) });

    [HttpPost]
    public async Task<IActionResult> Create([Bind(Prefix = "NewUser")] CreateUserModel input)
    {
        if (ModelState.IsValid)
        {
            var errors = await users.CreateAsync(
                new NewUser(input.FullName, input.Email, input.Password, input.Role));
            if (errors.Count == 0)
            {
                TempData["Message"] = "User created.";
                return RedirectToAction(nameof(Index));
            }
            foreach (var error in errors) ModelState.AddModelError("", error);
        }

        return View(nameof(Index),
            new UsersPageModel { Users = await users.SearchAsync(null), NewUser = input });
    }
}
