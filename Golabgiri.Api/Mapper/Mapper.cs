using Golabgiri.Api.Dto;
using Golabgiri.Api.Dto.ProductDto;
using Golabgiri.Api.Dto.UserDto;
using Golabgiri.Api.Models;

namespace Golabgiri.Api.Mapper;

public static class Mapper
{

    public static User RegisterDtoMapToUser(this RegisterDto registerDto)
    {
        return new User()
        {
            Id = Guid.NewGuid(),
            UserName = registerDto.Username,
            Password = registerDto.Password,
        };
    }
    
    public static Product ProductDtoMapToProduct(this ProductDto productDto)
    {
        return new Product()
        {
            Id = productDto.Id,
            Name = productDto.Name,
            Price = productDto.Price,
            Stock = productDto.Stock
        };
    }
    public static ProductDto ProductMapToProductDto(this Product product)
    {
        return new ProductDto()
        {
            Id = product.Id,
            Name = product.Name,
            Price = product.Price,
            Stock =  product.Stock
        };
    }

    public static ProductDto AddProductDtoMapToProductDto(this AddProductDto addProductDto)
    {
        return new ProductDto()
        {
            Id = Guid.NewGuid(),
            Name = addProductDto.Name,
            Price =  addProductDto.Price,
            Stock =   addProductDto.Stock
        };
    }
    public static Product AddProductDtoMapToProduct(this AddProductDto addProductDto)
    {
        return new Product()
        {
            Id = Guid.NewGuid(),
            Name = addProductDto.Name,
            Price =  addProductDto.Price,
            Stock =   addProductDto.Stock
        };
    }
    
}