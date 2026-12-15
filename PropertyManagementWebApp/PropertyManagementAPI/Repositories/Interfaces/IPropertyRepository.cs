using PropertyManagementAPI.Models;

namespace PropertyManagementAPI.Repositories.Interfaces;
public interface IPropertyRepository
{
    Task<IEnumerable<Property>> GetAllAsync();

    Task<Property?> GetByIdAsync(int id);

    Task AddAsync(Property property);
}