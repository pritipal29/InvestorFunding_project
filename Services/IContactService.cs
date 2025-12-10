using InvestorFunding_Project.DTOs;

namespace InvestorFunding_Project.Services;

public interface IContactService
{
    Task<IEnumerable<ContactDto>> GetAllAsync();
    Task<ContactDto?> GetByIdAsync(int id);
    Task<ContactDto> CreateAsync(ContactCreateDto dto);
    Task<bool> UpdateAsync(int id, ContactUpdateDto dto);
    Task<bool> DeleteAsync(int id);
}

