using Golabgiri.Application.Repositories;
using Golabgiri.Domain.Entities.Units;
using Golabgiri.Domain.Entities.Users;
using Golabgiri.Infrastracture.Context;

namespace Golabgiri.Infrastracture.Persistence.SqlServer.Ef_Core.Repositories;

public class UnitRepository(ApplicationDbContext context):GenericRepository<Unit>(context),IUnitRepository;