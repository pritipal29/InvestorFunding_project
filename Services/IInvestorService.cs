using InvestorFunding_Project.DTOs;

namespace InvestorFunding_Project.Services;

public interface IInvestorService
{
    Task<IEnumerable<InvestorDto>> GetAllAsync();
    Task<InvestorDto?> GetByIdAsync(int id);
    Task<InvestorDto> CreateAsync(InvestorCreateDto dto);
    Task<bool> UpdateAsync(int id, InvestorUpdateDto dto);
    Task<bool> DeleteAsync(int id);
}

