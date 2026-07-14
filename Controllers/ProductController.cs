using Microsoft.AspNetCore.Mvc;
using Entities.Dtos;
using Services.Contracts;
using StoreApp.Models;

namespace StoreApp.Controllers;

public class ProductController : Controller
{
    private readonly IServiceManager _manager;

    public ProductController(IServiceManager manager)
    {
        _manager = manager;
    }

    public IActionResult Index([FromQuery] ProductParameters parameters)
    {
        var products = _manager.ProductService.GetProducts(
            parameters,
            false);

        var model = new ProductListViewModel
        {
            Products = products,
            MetaData = products.MetaData,
            ProductParameters = parameters
        };

        return View(model);
    }

    public IActionResult Get(int id)
    {
        var product = _manager.ProductService.GetOneProduct(id, false);

        if (product is null)
            return NotFound();

        return View(product);
    }
}