using Golabgiri.Api.Dto.ProductDto;
using Golabgiri.Api.IServices;
using Golabgiri.Api.Middlewares;
using Microsoft.AspNetCore.Mvc;

namespace Golabgiri.Api.Controller;
[Route("api/[controller]")]
[ApiController]
[ServiceFilter(typeof(AuthorizeActionFilter))]
public class ProductController(IProductService productService) : ControllerBase
{
    [HttpGet]
    [ServiceFilter(typeof(AuthorizeActionFilter))]
    public IActionResult Get()
    {
        productService.GetAll();
        return Ok();
    }

    [HttpPost]
    public IActionResult Create([FromBody] AddProductDto addProductDto)
    {
        productService.Create(addProductDto);
        return Ok();
    }

    [HttpPut]
    public IActionResult Update([FromBody] ProductUpdateDto productUpdateDto)
    {
        productService.Update(productUpdateDto);
        return Ok();
    }

    [HttpGet("{id}")]
    public IActionResult GetById(Guid id)
    {
        var result = productService.GetById(id);
        if (result == null) return NotFound();
        return Ok(result);
    }
    [HttpDelete("{id}")]
    public IActionResult Delete(Guid id)
    {
        var result =  productService.Delete(id);
        if (!result) return NotFound();
        return NoContent();
    }
    
}