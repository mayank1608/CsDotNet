using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using PropertyManagementAPI.DTOs;
using PropertyManagementAPI.Services;
using PropertyManagementAPI.Services.Interfaces;
using PropertyManagementAPI.Repositories;
using PropertyManagementAPI.Repositories.Interfaces;

[EnableCors("AllowAngular")] // Enables CORS at controller level so can be accessed only from AllowAngular CORS policy in program.cs
[ApiController]
[Route("api/[controller]")]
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

    [DisableCors] // Disabled CORS so can be access from any origin
    public async Task<IEnumerable<PropertyResponseDto>>
            GetAllAsync()
    {
        var properties = await _repo.GetAllAsync();

        return _mapper.Map<
            IEnumerable<PropertyResponseDto>>
            (properties);
    }

    public async Task CreateAsync(PropertyCreateDto dto)
    {
        var property =
            _mapper.Map<Property>(dto);

        await _repo.AddAsync(property);
    }
}