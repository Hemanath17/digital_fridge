using System.Data;

namespace SmartChefShopper.Api.Data;

public interface IDbConnectionFactory
{
    IDbConnection CreateConnection();
}


