using Golabgiri.Application.Repositories;
using Golabgiri.Domain.Entities.Users;
using Golabgiri.Infrastracture.Context;

namespace Golabgiri.Infrastracture.Persistence.SqlServer.Ef_Core.Repositories;

public class UserRepository(ApplicationDbContext context):GenericRepository<User>(context),IUserRepository;