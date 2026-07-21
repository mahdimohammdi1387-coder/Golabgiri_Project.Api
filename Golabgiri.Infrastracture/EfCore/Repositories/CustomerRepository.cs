using Golabgiri.Application.Repositories;
using Golabgiri.Domain.Entities.Customers;
using Golabgiri.Infrastracture.Context;

namespace Golabgiri.Infrastracture.Persistence.SqlServer.Ef_Core.Repositories;

public class CustomerRepository(ApplicationDbContext context):GenericRepository<Customer>(context),ICustomerRepository;