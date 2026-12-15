using PropertyManagementAPI.DTOs;

namespace PropertyManagementAPI.Services.Interfaces;

public interface IPropertyService
{
    Task<IEnumerable<PropertyResponseDto?>> GetAllAsync(); 
    Task<PropertyResponseDto?> GetByIdAsync(); 
    Task CreateAsync(PropertyCreateDto dto);
}
