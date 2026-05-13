using Microsoft.EntityFrameworkCore;
using PcComponentsApi.Data;
using PcComponentsApi.Models;

namespace PcComponentsApi.Repositories;

public class PcsRepository : IPcsRepository
{
    private readonly AppDbContext _context;

    public PcsRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Pc>> GetAllAsync()
    {
        return await _context.PCs
            .AsNoTracking()
            .OrderBy(pc => pc.Id)
            .ToListAsync();
    }

    public async Task<Pc?> GetByIdAsync(int id)
    {
        return await _context.PCs
            .FirstOrDefaultAsync(pc => pc.Id == id);
    }

    public async Task<Pc?> GetWithComponentsAsync(int id)
    {
        return await _context.PCs
            .AsNoTracking()
            .Include(pc => pc.PcComponents)
                .ThenInclude(pcComponent => pcComponent.Component)
                    .ThenInclude(component => component.Manufacturer)
            .Include(pc => pc.PcComponents)
                .ThenInclude(pcComponent => pcComponent.Component)
                    .ThenInclude(component => component.Type)
            .FirstOrDefaultAsync(pc => pc.Id == id);
    }

    public async Task AddAsync(Pc pc)
    {
        await _context.PCs.AddAsync(pc);
    }

    public void Delete(Pc pc)
    {
        _context.PCs.Remove(pc);
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}
