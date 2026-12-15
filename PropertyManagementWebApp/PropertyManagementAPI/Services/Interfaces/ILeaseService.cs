using PropertyManagementAPI.DTOs;

namespace PropertyManagementAPI.Services.Interfaces;

public interface ILeaseService
{
    Task<IEnumerable<LeaseResponseDto?>> GetAllAsync();
    Task CreateAsync(LeaseCreateDto dto);
}
