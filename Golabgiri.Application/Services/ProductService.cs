using Golabgiri.Application.Dtos;
using Golabgiri.Application.Repositories;
using Golabgiri.Domain.Entities.Products;
using Golabgiri.Domain.Exceptions;

namespace Golabgiri.Application.Services;

public class ProductService(IProductRepository productRepository)
{
    public async Task<IReadOnlyList<ProductDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var products = await productRepository.GetAllAsync(cancellationToken);
        return products.Select(ToDto).ToList();
    }

    public async Task<ProductDto> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        var product = await productRepository.GetByIdAsync(id, cancellationToken)
                      ?? throw new EntityNotFoundException(nameof(Product), id);

        return ToDto(product);
    }

    public async Task<ProductDto> CreateAsync(CreateProductDto dto, CancellationToken cancellationToken = default)
    {
        var product = new Product(0, dto.Name,dto.ProductUnitId, dto.UnitPrice,dto.Description);

        await productRepository.AddAsync(product, cancellationToken);
        await productRepository.SaveChangesAsync(cancellationToken);

        return ToDto(product);
    }

    public async Task<ProductDto> UpdateAsync(long id, UpdateProductDto dto,
        CancellationToken cancellationToken = default)
    {
        var product = await productRepository.GetByIdAsync(id, cancellationToken)
                      ?? throw new EntityNotFoundException(nameof(Product), id);

        product.Update(dto.Name, dto.ProductUnitId, dto.UnitPrice,dto.Description);
        productRepository.Update(product);
        await productRepository.SaveChangesAsync(cancellationToken);

        return ToDto(product);
    }

    public async Task DeleteAsync(long id, CancellationToken cancellationToken = default)
    {
        var product = await productRepository.GetByIdAsync(id, cancellationToken)
                      ?? throw new EntityNotFoundException(nameof(Product), id);

        productRepository.Update(product);
        await productRepository.SaveChangesAsync(cancellationToken);
    }

    private static ProductDto ToDto(Product product) => new(
        product.Id,
        product.Name,
        product.ProductUnitId,
        product.UnitPrice,
        product.Value,
        product.Description);
}