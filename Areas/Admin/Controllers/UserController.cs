using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Entities.Dtos;
using Entities.Models;
using StoreApp.Areas.Admin.Models;

namespace StoreApp.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class UserController : Controller
{
    private readonly UserManager<AppUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;

    public UserController(
        UserManager<AppUser> userManager,
        RoleManager<IdentityRole> roleManager)
    {
        _userManager = userManager;
        _roleManager = roleManager;
    }

    // LIST
    public async Task<IActionResult> Index()
    {
        var users = _userManager.Users.ToList();

        var model = new List<UserListViewModel>();

        foreach (var user in users)
        {
            var role = (await _userManager.GetRolesAsync(user))
                .FirstOrDefault() ?? "";

            model.Add(new UserListViewModel
            {
                User = user,
                Role = role
            });
        }

        return View(model);
    }

    // CREATE
    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(UserCreateDto model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var user = new AppUser
        {
            UserName = model.UserName,
            FullName = model.FullName,
            Email = model.Email
        };

        var result = await _userManager.CreateAsync(user, model.Password);

        if (result.Succeeded)
        {
            await _userManager.AddToRoleAsync(user, "User");
            return RedirectToAction(nameof(Index));
        }

        foreach (var error in result.Errors)
        {
            ModelState.AddModelError(string.Empty, error.Description);
        }

        return View(model);
    }

    // UPDATE (GET)
    [HttpGet]
    public async Task<IActionResult> Update(string id)
    {
        var user = await _userManager.FindByIdAsync(id);

        if (user == null)
            return NotFound();

        var model = new UserUpdateDto
        {
            Id = user.Id,
            UserName = user.UserName!,
            FullName = user.FullName ?? string.Empty,
            Email = user.Email!
        };

        return View(model);
    }

    // UPDATE (POST)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(UserUpdateDto model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var user = await _userManager.FindByIdAsync(model.Id);

        if (user == null)
            return NotFound();

        user.UserName = model.UserName;
        user.FullName = model.FullName;
        user.Email = model.Email;

        var result = await _userManager.UpdateAsync(user);

        if (result.Succeeded)
            return RedirectToAction(nameof(Index));

        foreach (var error in result.Errors)
        {
            ModelState.AddModelError(string.Empty, error.Description);
        }

        return View(model);
    }

    // DELETE (GET)
    [HttpGet]
    public async Task<IActionResult> Delete(string id)
    {
        var user = await _userManager.FindByIdAsync(id);

        if (user == null)
            return NotFound();

        return View(user);
    }

    // DELETE (POST)
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(string id)
    {
        var user = await _userManager.FindByIdAsync(id);

        if (user == null)
            return NotFound();

        if (await _userManager.IsInRoleAsync(user, "Admin"))
        {
            TempData["Error"] = "Admin user cannot be deleted.";
            return RedirectToAction(nameof(Index));
        }

        await _userManager.DeleteAsync(user);

        return RedirectToAction(nameof(Index));
    }

    // CHANGE ROLE (GET)
    [HttpGet]
    public async Task<IActionResult> ChangeRole(string id)
    {
        var user = await _userManager.FindByIdAsync(id);

        if (user == null)
            return NotFound();

        var roles = _roleManager.Roles
            .Select(r => r.Name!)
            .ToList();

        var currentRole = (await _userManager.GetRolesAsync(user))
            .FirstOrDefault();

        var model = new RoleAssignDto
        {
            UserId = user.Id,
            UserName = user.UserName!,
            Role = currentRole ?? "",
            Roles = roles
        };

        return View(model);
    }

    // CHANGE ROLE (POST)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangeRole(RoleAssignDto model)
    {
        var user = await _userManager.FindByIdAsync(model.UserId);

        if (user == null)
            return NotFound();

        var currentRoles = await _userManager.GetRolesAsync(user);

        await _userManager.RemoveFromRolesAsync(user, currentRoles);

        await _userManager.AddToRoleAsync(user, model.Role);

        return RedirectToAction(nameof(Index));
    }
}