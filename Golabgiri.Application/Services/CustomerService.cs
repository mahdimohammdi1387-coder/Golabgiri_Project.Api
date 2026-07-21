using Golabgiri.Application.Dtos;
using Golabgiri.Application.Repositories;
using Golabgiri.Domain.Entities.Customers;
using Golabgiri.Domain.Entities.Products;
using Golabgiri.Domain.Enums;
using Golabgiri.Domain.Exceptions;

namespace Golabgiri.Application.Services;

public class CustomerService(ICustomerRepository  customerRepository)
{
        public async Task<IReadOnlyList<CustomerDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var customers = await customerRepository.GetAllAsync(cancellationToken);
        return customers.Select(ToDto).ToList();
    }

    public async Task<CustomerDto> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        var customer = await customerRepository.GetByIdAsync(id, cancellationToken)
                      ?? throw new EntityNotFoundException(nameof(Product), id);

        return ToDto(customer);
    }

    public async Task<CustomerDto> CreateAsync(CreateCustomerDto dto,CustomerType customerType, CancellationToken cancellationToken = default)
    {
        var customer = new Customer(dto.Name,customerType,dto.Family,dto.PhoneNumber,dto.Address);

        await customerRepository.AddAsync(customer, cancellationToken);
        await customerRepository.SaveChangesAsync(cancellationToken);

        return ToDto(customer);
    }

    public async Task<CustomerDto> UpdateAsync(long id, UpdateCustomerDto dto,
        CancellationToken cancellationToken = default)
    {
        var customer = await customerRepository.GetByIdAsync(id, cancellationToken)
                      ?? throw new EntityNotFoundException(nameof(Product), id);

        customer.Update(dto.Name, dto.Family,dto.CustomerType,dto.Address);
        customerRepository.Update(customer);
        await customerRepository.SaveChangesAsync(cancellationToken);

        return ToDto(customer);
    }

    public async Task DeleteAsync(long id, CancellationToken cancellationToken = default)
    {
        var product = await customerRepository.GetByIdAsync(id, cancellationToken)
                      ?? throw new EntityNotFoundException(nameof(Product), id);

        customerRepository.Update(product);
        await customerRepository.SaveChangesAsync(cancellationToken);
    }

    private static CustomerDto ToDto(Customer customer) => new(
        customer.Id,
        customer.Name,
        customer.Family,
        customer.CustomerType,
        customer.PhoneNumber,
        customer.Address,
        customer.Debit,
        customer.Credit);
}