using AutoMapper;
using PropertyManagementAPI.Repositories;
using PropertyManagementAPI.Repositories.Interfaces;
using PropertyManagementAPI.Services;
using PropertyManagementAPI.Services.Interfaces;
using PropertyManagementAPI.DTOs;

namespace PropertyManagementAPI.Services;

public class PropertyService : IPropertyService
{
    private readonly IPropertyRepository _repo;
    private readonly IMapper _mapper;

    public PropertyService(
        IPropertyRepository repo,
        IMapper mapper)
    {
        _repo = repo;
        _mapper = mapper;
    }

    public async Task<IEnumerable<PropertyResponseDto>>
        GetAllAsync()
    {
        var properties = await _repo.GetAllAsync();

        if (properties == null)
        {
            throw new NotFoundException(
                $"Properties not found");
        }

        return _mapper.Map<
            IEnumerable<PropertyResponseDto>>
            (properties);
    }

    public async Task<PropertyResponseDto>
        GetByIdAsync(int id)
    {
        var property = await _repo.GetByIdAsync();

        if (property == null)
        {
            throw new NotFoundException(
                $"Property with Id {id} not found");
        }

        return _mapper.Map<PropertyResponseDto>(property);
    }

    public async Task CreateAsync(PropertyCreateDto dto)
    {
        var property =
            _mapper.Map<Property>(dto);

        await _repo.AddAsync(property);
    }
}