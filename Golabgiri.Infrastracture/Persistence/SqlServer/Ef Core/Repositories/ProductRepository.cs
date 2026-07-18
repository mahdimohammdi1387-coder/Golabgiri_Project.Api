using Golabgiri.Application.Repositories;
using Golabgiri.Domain.Entities.Products;
using Golabgiri.Infrastracture.Context;

namespace Golabgiri.Infrastracture.Persistence.SqlServer.Ef_Core.Repositories;

public class ProductRepository(ApplicationDbContext context) : GenericRepository<Product>(context), IProductRepository;