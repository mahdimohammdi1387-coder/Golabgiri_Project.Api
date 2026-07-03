using System.ComponentModel.DataAnnotations;

namespace Golabgiri.Api.Dto.ProductDto;

public class AddProductDto
{
    [Required(ErrorMessage = "نام محصول الزامی است")]
    public string Name { get; set; } = null!;
    public decimal Price { get; set; }
    
    public int Stock { get; set; }
}