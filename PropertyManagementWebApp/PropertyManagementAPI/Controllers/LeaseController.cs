using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using PropertyManagementAPI.DTOs;
using PropertyManagementAPI.Services;
using PropertyManagementAPI.Services.Interfaces;
using PropertyManagementAPI.Repositories;
using PropertyManagementAPI.Repositories.Interfaces;

[ApiController]
[Route("api/[controller]")]
public class LeaseController : ControllerBase
{
    private readonly ILeaseRepository _repo;

    private readonly IMapper _mapper;

    public LeaseController(
        ILeaseRepository repo,
        IMapper mapper)
    {
        _repo = repo;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var leases =
            await _repo.GetAllAsync();

        return Ok(
            _mapper.Map
            <IEnumerable<LeaseResponseDto>>
            (leases));
    }

    [HttpPost]
    public async Task<IActionResult>
        Create(LeaseCreateDto dto)
    {
        var lease =
            _mapper.Map<Lease>(dto);

        await _repo.AddAsync(lease);

        return Ok();
    }
}