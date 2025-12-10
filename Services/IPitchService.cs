using InvestorFunding_Project.DTOs;

namespace InvestorFunding_Project.Services;

public interface IPitchService
{
    Task<IEnumerable<PitchDto>> GetAllAsync();
    Task<PitchDto?> GetByIdAsync(int id);
    Task<PitchDto> CreateAsync(PitchCreateDto dto);
    Task<bool> UpdateAsync(int id, PitchUpdateDto dto);
    Task<bool> DeleteAsync(int id);
}

