using System.Data;

namespace Golabgiri.Infrastracture.Dapper;

public interface IDbConnectionFactory
{
    IDbConnection CreateConnection();
}