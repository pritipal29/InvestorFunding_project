using InvestorFunding_Project.DTOs;

namespace InvestorFunding_Project.Services;

public interface IDealService
{
    Task<IEnumerable<DealDto>> GetAllAsync();
    Task<DealDto?> GetByIdAsync(int id);
    Task<DealDto> CreateAsync(DealCreateDto dto);
    Task<bool> UpdateAsync(int id, DealUpdateDto dto);
    Task<bool> DeleteAsync(int id);
}

