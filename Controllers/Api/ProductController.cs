using Entities.Dtos;
using Microsoft.AspNetCore.Mvc;
using Services.Contracts;

namespace StoreApp.Controllers.Api;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IServiceManager _manager;

    public ProductsController(IServiceManager manager)
    {
        _manager = manager;
    }

    // GET: api/products
    [HttpGet]
    public IActionResult GetAll()
    {
        var products = _manager.ProductService.GetAllProducts(false);

        return Ok(products);
    }

    // GET: api/products/5
    [HttpGet("{id}")]
    public IActionResult Get(int id)
    {
        var product = _manager.ProductService.GetOneProduct(id, false);

        if (product == null)
            return NotFound();

        return Ok(product);
    }

    // POST: api/products
    [HttpPost]
    public IActionResult Create([FromBody] ProductDto productDto)
    {
        _manager.ProductService.CreateProduct(productDto);

        return CreatedAtAction(
            nameof(Get),
            new { id = productDto.ProductId },
            productDto);
    }

    // PUT: api/products/5
    [HttpPut("{id}")]
    public IActionResult Update(int id, [FromBody] ProductDto productDto)
    {
        if (id != productDto.ProductId)
            return BadRequest();

        var product = _manager.ProductService.GetOneProduct(id, false);

        if (product == null)
            return NotFound();

        _manager.ProductService.UpdateProduct(productDto);

        return NoContent();
    }

    // DELETE: api/products/5
    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var product = _manager.ProductService.GetOneProduct(id, false);

        if (product == null)
            return NotFound();

        _manager.ProductService.DeleteProduct(id);

        return NoContent();
    }
}