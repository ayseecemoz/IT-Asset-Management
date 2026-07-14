using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Services.Contracts;
using Entities.Models;
using StoreApp.Areas.Admin.Models;

namespace StoreApp.Areas.Admin.Controllers;

[Area("Admin")]
public class DashboardController : Controller
{
    private readonly IServiceManager _manager;
    private readonly UserManager<AppUser> _userManager;

    public DashboardController(
        IServiceManager manager,
        UserManager<AppUser> userManager)
    {
        _manager = manager;
        _userManager = userManager;
    }

    public IActionResult Index()
    {
        var products = _manager.ProductService.GetAllProducts(false);
        var categories = _manager.CategoryService.GetAllCategories(false);

        var model = new DashboardViewModel
        {
            TotalAssets = products.Count(),
            TotalCategories = categories.Count(),
            TotalUsers = _userManager.Users.Count(),
            TotalValue = products.Sum(x => x.Price)
        };

        return View(model);
    }
}