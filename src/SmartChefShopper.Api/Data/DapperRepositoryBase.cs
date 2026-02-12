using System.Data;

namespace SmartChefShopper.Api.Data;

public abstract class DapperRepositoryBase
{
    private readonly IDbConnectionFactory _connectionFactory;

    protected DapperRepositoryBase(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    protected async Task<T> WithConnectionAsync<T>(Func<IDbConnection, Task<T>> action)
    {
        using var connection = _connectionFactory.CreateConnection();
        return await action(connection);
    }

    protected async Task WithConnectionAsync(Func<IDbConnection, Task> action)
    {
        using var connection = _connectionFactory.CreateConnection();
        await action(connection);
    }
}


