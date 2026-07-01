using Golabgiri.Api.Dto;
using Golabgiri.Api.Dto.ProductDto;
using Golabgiri.Api.IServices;
using Golabgiri.Api.Models;

namespace Golabgiri.Api.Services;

public class ProductService:IProductService
{
    private static List<Product> _products = [];

    public List<ProductDto> GetAll()
    {
        return _products.Select(c => Mapper.Mapper.ProductMapToProductDto(c)).ToList();
    }

    public Product? GetById(Guid id)
    {
        return _products.FirstOrDefault(c => c.Id == id);

    }

    public bool Create(AddProductDto dto)
    {
        try
        {
            var product=Mapper.Mapper.AddProductDtoMapToProduct(dto);
            _products.Add(product);
            return true;
        }
        catch 
        {
            return false;
        }
      
        
    }

    public bool Update(ProductUpdateDto dto)
    {
        try
        {
            var entity=GetById(dto.Id);
            if (entity == null) return false;

            entity.Name = dto.Name;
            entity.Price = dto.Price;
            entity.Stock = dto.Stock;
            return true;
        }
        catch 
        {
            return false;
        }
    }

    public bool Delete(Guid id)
    {
        try
        {
            var  entity=GetById(id);
            if (entity == null) return false;
            _products.Remove(entity);
            return true;
        }
        catch (Exception e)
        {
            return false;
        }
    }
}