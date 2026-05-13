using PcComponentsApi.DTOs;

namespace PcComponentsApi.Services;

public interface IPcsService
{
    Task<List<PcResponseDto>> GetAllAsync();
    Task<PcDetailsResponseDto?> GetWithComponentsAsync(int id);
    Task<PcResponseDto> CreateAsync(PcCreateUpdateDto request);
    Task<bool> UpdateAsync(int id, PcCreateUpdateDto request);
    Task<bool> DeleteAsync(int id);
}
