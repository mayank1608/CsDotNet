using AutoMapper;
using PropertyManagementAPI.Repositories;
using PropertyManagementAPI.Repositories.Interfaces;
using PropertyManagementAPI.Services;
using PropertyManagementAPI.Services.Interfaces;
using PropertyManagementAPI.DTOs;

namespace PropertyManagementAPI.Services;

public class LeaseService : ILeaseService 
{   
    public LeaseService(
        ILeaseRepository repo,
        IMapper mapper)
    {
        _repo = repo;
        _mapper = mapper;
    }

    public async Task<IEnumerable<LeaseResponseDto>>
        GetAllAsync()
    {
        var lease = await _repo.GetAllAsync();

        return _mapper.Map<
            IEnumerable<LeaseResponseDto>>
            (lease);
    }

    public async Task CreateAsync(LeaseCreateDto dto)
    {
        var lease =
            _mapper.Map<Lease>(dto);

        await _repo.AddAsync(lease);
    }
}
