using PcComponentsApi.DTOs;
using PcComponentsApi.Models;
using PcComponentsApi.Repositories;

namespace PcComponentsApi.Services;

public class PcsService : IPcsService
{
    private readonly IPcsRepository _pcsRepository;

    public PcsService(IPcsRepository pcsRepository)
    {
        _pcsRepository = pcsRepository;
    }

    public async Task<List<PcResponseDto>> GetAllAsync()
    {
        var pcs = await _pcsRepository.GetAllAsync();
        return pcs.Select(ToPcResponse).ToList();
    }

    public async Task<PcDetailsResponseDto?> GetWithComponentsAsync(int id)
    {
        var pc = await _pcsRepository.GetWithComponentsAsync(id);
        if (pc is null)
        {
            return null;
        }

        return new PcDetailsResponseDto
        {
            Id = pc.Id,
            Name = pc.Name,
            Weight = pc.Weight,
            Warranty = pc.Warranty,
            CreatedAt = pc.CreatedAt,
            Stock = pc.Stock,
            Components = pc.PcComponents
                .OrderBy(pcComponent => pcComponent.ComponentCode)
                .Select(pcComponent => new PcComponentResponseDto
                {
                    Amount = pcComponent.Amount,
                    Component = new ComponentResponseDto
                    {
                        Code = pcComponent.Component.Code,
                        Name = pcComponent.Component.Name,
                        Description = pcComponent.Component.Description,
                        Manufacturer = new ComponentManufacturerResponseDto
                        {
                            Id = pcComponent.Component.Manufacturer.Id,
                            Abbreviation = pcComponent.Component.Manufacturer.Abbreviation,
                            FullName = pcComponent.Component.Manufacturer.FullName,
                            FoundationDate = pcComponent.Component.Manufacturer.FoundationDate
                        },
                        Type = new ComponentTypeResponseDto
                        {
                            Id = pcComponent.Component.Type.Id,
                            Abbreviation = pcComponent.Component.Type.Abbreviation,
                            Name = pcComponent.Component.Type.Name
                        }
                    }
                })
                .ToList()
        };
    }

    public async Task<PcResponseDto> CreateAsync(PcCreateUpdateDto request)
    {
        var pc = new Pc
        {
            Name = request.Name,
            Weight = request.Weight,
            Warranty = request.Warranty,
            CreatedAt = request.CreatedAt,
            Stock = request.Stock
        };

        await _pcsRepository.AddAsync(pc);
        await _pcsRepository.SaveChangesAsync();

        return ToPcResponse(pc);
    }

    public async Task<bool> UpdateAsync(int id, PcCreateUpdateDto request)
    {
        var pc = await _pcsRepository.GetByIdAsync(id);
        if (pc is null)
        {
            return false;
        }

        pc.Name = request.Name;
        pc.Weight = request.Weight;
        pc.Warranty = request.Warranty;
        pc.CreatedAt = request.CreatedAt;
        pc.Stock = request.Stock;

        await _pcsRepository.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var pc = await _pcsRepository.GetByIdAsync(id);
        if (pc is null)
        {
            return false;
        }

        _pcsRepository.Delete(pc);
        await _pcsRepository.SaveChangesAsync();
        return true;
    }

    private static PcResponseDto ToPcResponse(Pc pc)
    {
        return new PcResponseDto
        {
            Id = pc.Id,
            Name = pc.Name,
            Weight = pc.Weight,
            Warranty = pc.Warranty,
            CreatedAt = pc.CreatedAt,
            Stock = pc.Stock
        };
    }
}
