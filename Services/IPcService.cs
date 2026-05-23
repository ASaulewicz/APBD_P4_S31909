using APBD_MP4_S31909.DTOs;

namespace APBD_MP4_S31909.Services;

public interface IPcService
{
    Task<IEnumerable<PcDto>> GetAllAsync();
    Task<PcDetailsDto?> GetByIdWithComponentsAsync(int id);
    Task<PcDto> CreateAsync(PcCreateUpdateDto dto);
    Task<bool> UpdateAsync(int id, PcCreateUpdateDto dto);
    Task<bool> DeleteAsync(int id);
}