using Microsoft.AspNetCore.Mvc;
using Services.Contracts;

namespace StoreApp.Controllers.Api;

[ApiController]
[Route("api/[controller]")]
public class CategoriesController : ControllerBase
{
    private readonly IServiceManager _manager;

    public CategoriesController(IServiceManager manager)
    {
        _manager = manager;
    }

    // GET: api/categories
    [HttpGet]
    public IActionResult GetAll()
    {
        var categories = _manager.CategoryService.GetAllCategories(false);

        return Ok(categories);
    }

    // GET: api/categories/1
    [HttpGet("{id}")]
    public IActionResult Get(int id)
    {
        var category = _manager.CategoryService
            .GetAllCategories(false)
            .FirstOrDefault(x => x.CategoryId == id);

        if (category == null)
            return NotFound();

        return Ok(category);
    }
}