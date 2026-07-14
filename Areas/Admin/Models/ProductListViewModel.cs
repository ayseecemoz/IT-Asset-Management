using Entities.Dtos;

namespace StoreApp.Models;

public class ProductListViewModel
{
    public IEnumerable<ProductDto> Products { get; set; }
        = Enumerable.Empty<ProductDto>();

    public MetaData MetaData { get; set; } = new();

    public ProductParameters ProductParameters { get; set; } = new();
}