using Entities.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services.Contracts;

namespace StoreApp.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class ProductController : Controller
{
    private readonly IServiceManager _manager;

    public ProductController(IServiceManager manager)
    {
        _manager = manager;
    }

    // LIST
    public IActionResult Index()
    {
        var model = _manager.ProductService.GetAllProducts(false);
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
    public IActionResult Create(ProductDto productDto, IFormFile? file)
    {
        if (!ModelState.IsValid)
            return View(productDto);

        if (file != null && file.Length > 0)
        {
            var fileName = Guid.NewGuid().ToString() +
                           Path.GetExtension(file.FileName);

            var path = Path.Combine(
                Directory.GetCurrentDirectory(),
                "wwwroot/images",
                fileName);

            using var stream = new FileStream(path, FileMode.Create);
            file.CopyTo(stream);

            productDto.ImageUrl = fileName;
        }

        _manager.ProductService.CreateProduct(productDto);

        return RedirectToAction(nameof(Index));
    }

    // UPDATE
    [HttpGet]
    public IActionResult Update(int id)
    {
        var productDto = _manager.ProductService.GetOneProduct(id, false);

        if (productDto == null)
            return NotFound();

        return View(productDto);
    }

[HttpPost]
[ValidateAntiForgeryToken]
public IActionResult Update(ProductDto productDto, IFormFile? file)
{
    if (!ModelState.IsValid)
        return View(productDto);

    if (file != null && file.Length > 0)
    {
        var fileName = Guid.NewGuid().ToString() +
                       Path.GetExtension(file.FileName);

        var path = Path.Combine(
            Directory.GetCurrentDirectory(),
            "wwwroot/images",
            fileName);

        using var stream = new FileStream(path, FileMode.Create);

        file.CopyTo(stream);

        productDto.ImageUrl = fileName;
    }

    _manager.ProductService.UpdateProduct(productDto);

    return RedirectToAction(nameof(Index));
}

    // DELETE
    [HttpGet]
    public IActionResult Delete(int id)
    {
        _manager.ProductService.DeleteProduct(id);

        return RedirectToAction(nameof(Index));
    }
}