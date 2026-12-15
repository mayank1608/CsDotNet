using Microsoft.EntityFrameworkCore;
using PropertyManagementAPI.Data;
using PropertyManagementAPI.Models;

namespace PropertyManagementAPI.Repositories;

public class LeaseRepository
{
    private readonly AppDbContext _context;

    public LeaseRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Lease>> GetAllAsync()
    {
        await _context.Lease.ToListAsync();
    }

    public async Task<IEnumerable<Lease>> AddAsync(Lease lease)
    {
        await _context.Lease.AddAsync(lease);
        await _context.SaveChangesAsync();
    }
}
