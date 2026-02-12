using SmartChefShopper.Api.Data.Models;

namespace SmartChefShopper.Api.Data.Repositories;

public interface IInventoryRepository
{
    Task<IReadOnlyList<InventoryItem>> GetAllAsync(CancellationToken ct);
    Task<IReadOnlyList<InventoryItem>> GetExpiringAsync(int daysAhead, CancellationToken ct);
    Task<InventoryItem?> GetByIdAsync(int id, CancellationToken ct);
    Task<int> AddAsync(InventoryItem item, CancellationToken ct);
    Task<bool> UpdateAsync(InventoryItem item, CancellationToken ct);
    Task<bool> DeleteAsync(int id, CancellationToken ct);
}


