using InvestorFunding_Project.DTOs;

namespace InvestorFunding_Project.Services;

public interface IClubService
{
    Task<IEnumerable<ClubDto>> GetAllAsync();
    Task<ClubDto?> GetByIdAsync(int id);
    Task<ClubDto> CreateAsync(ClubCreateDto dto);
    Task<bool> UpdateAsync(int id, ClubUpdateDto dto);
    Task<bool> DeleteAsync(int id);
}

