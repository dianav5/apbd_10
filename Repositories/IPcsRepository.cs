using PcComponentsApi.Models;

namespace PcComponentsApi.Repositories;

public interface IPcsRepository
{
    Task<List<Pc>> GetAllAsync();
    Task<Pc?> GetByIdAsync(int id);
    Task<Pc?> GetWithComponentsAsync(int id);
    Task AddAsync(Pc pc);
    void Delete(Pc pc);
    Task SaveChangesAsync();
}
