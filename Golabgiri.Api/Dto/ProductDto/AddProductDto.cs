using System.ComponentModel.DataAnnotations;

namespace Golabgiri.Api.Dto.ProductDto;

public class AddProductDto
{
    [Required(ErrorMessage = "نام محصول الزامی است")]
    public string Name { get; set; } = null!;
    [MinLength(1, ErrorMessage = "قیمت باید بزرگتر از صفر باشد")]
    public decimal Price { get; set; }

    [Range(0, int.MaxValue)]
    public int Stock { get; set; }
}