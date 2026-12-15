using PropertyManagementAPI.Models;

namespace PropertyManagementAPI.Repositories.Interfaces;

public interface ILeaseRepository
{
    Task<IEnumerable<Lease>> GetAllAsync();

    Task AddAsync(Lease lease);
}
