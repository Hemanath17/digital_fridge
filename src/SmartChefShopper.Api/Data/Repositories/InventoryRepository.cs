using Dapper;
using SmartChefShopper.Api.Data.Models;

namespace SmartChefShopper.Api.Data.Repositories;

public sealed class InventoryRepository : DapperRepositoryBase, IInventoryRepository
{
    public InventoryRepository(IDbConnectionFactory connectionFactory) : base(connectionFactory)
    {
    }

    public Task<IReadOnlyList<InventoryItem>> GetAllAsync(CancellationToken ct)
    {
        const string sql = """
                           SELECT
                               Id,
                               ItemName,
                               Quantity,
                               Unit,
                               Category,
                               ExpiryDate,
                               DateAdded
                           FROM Inventory
                           ORDER BY ExpiryDate ASC, ItemName ASC;
                           """;

        return WithConnectionAsync<IReadOnlyList<InventoryItem>>(async connection =>
        {
            var rows = await connection.QueryAsync<InventoryItem>(
                new CommandDefinition(sql, parameters: null, cancellationToken: ct));

            return rows.AsList();
        });
    }

    public Task<IReadOnlyList<InventoryItem>> GetExpiringAsync(int daysAhead, CancellationToken ct)
    {
        if (daysAhead < 0) daysAhead = 0;
        if (daysAhead > 365) daysAhead = 365;

        const string sql = """
                           SELECT
                               Id,
                               ItemName,
                               Quantity,
                               Unit,
                               Category,
                               ExpiryDate,
                               DateAdded
                           FROM Inventory
                           WHERE ExpiryDate <= DATE_ADD(CURDATE(), INTERVAL @daysAhead DAY)
                           ORDER BY ExpiryDate ASC, ItemName ASC;
                           """;

        return WithConnectionAsync<IReadOnlyList<InventoryItem>>(async connection =>
        {
            var rows = await connection.QueryAsync<InventoryItem>(
                new CommandDefinition(sql, new { daysAhead }, cancellationToken: ct));

            return rows.AsList();
        });
    }

    public Task<InventoryItem?> GetByIdAsync(int id, CancellationToken ct)
    {
        const string sql = """
                           SELECT
                               Id,
                               ItemName,
                               Quantity,
                               Unit,
                               Category,
                               ExpiryDate,
                               DateAdded
                           FROM Inventory
                           WHERE Id = @id;
                           """;

        return WithConnectionAsync(async connection =>
        {
            var item = await connection.QuerySingleOrDefaultAsync<InventoryItem>(
                new CommandDefinition(sql, new { id }, cancellationToken: ct));

            return item;
        });
    }

    public Task<int> AddAsync(InventoryItem item, CancellationToken ct)
    {
        const string sql = """
                           INSERT INTO Inventory
                               (ItemName, Quantity, Unit, Category, ExpiryDate, DateAdded)
                           VALUES
                               (@ItemName, @Quantity, @Unit, @Category, @ExpiryDate, UTC_TIMESTAMP());

                           SELECT LAST_INSERT_ID();
                           """;

        return WithConnectionAsync(async connection =>
        {
            var id = await connection.ExecuteScalarAsync<long>(
                new CommandDefinition(sql, new
                {
                    item.ItemName,
                    item.Quantity,
                    item.Unit,
                    item.Category,
                    item.ExpiryDate
                }, cancellationToken: ct));

            return (int)id;
        });
    }

    public Task<bool> UpdateAsync(InventoryItem item, CancellationToken ct)
    {
        const string sql = """
                           UPDATE Inventory
                           SET
                               ItemName = @ItemName,
                               Quantity = @Quantity,
                               Unit = @Unit,
                               Category = @Category,
                               ExpiryDate = @ExpiryDate
                           WHERE Id = @Id;
                           """;

        return WithConnectionAsync(async connection =>
        {
            var affected = await connection.ExecuteAsync(
                new CommandDefinition(sql, new
                {
                    item.Id,
                    item.ItemName,
                    item.Quantity,
                    item.Unit,
                    item.Category,
                    item.ExpiryDate
                }, cancellationToken: ct));

            return affected > 0;
        });
    }

    public Task<bool> DeleteAsync(int id, CancellationToken ct)
    {
        const string sql = """
                           DELETE FROM Inventory
                           WHERE Id = @id;
                           """;

        return WithConnectionAsync(async connection =>
        {
            var affected = await connection.ExecuteAsync(
                new CommandDefinition(sql, new { id }, cancellationToken: ct));

            return affected > 0;
        });
    }
}


