using AutoMapper;
using InvestorFunding_Project.DTOs;
using InvestorFunding_Project.Models;
using InvestorFunding_Project.Repositories;

namespace InvestorFunding_Project.Services;

public class ContactService : IContactService
{
    private readonly IGenericRepository<Contact> _repository;
    private readonly IMapper _mapper;

    public ContactService(IGenericRepository<Contact> repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<ContactDto> CreateAsync(ContactCreateDto dto)
    {
        var entity = _mapper.Map<Contact>(dto);
        await _repository.AddAsync(entity);
        return _mapper.Map<ContactDto>(entity);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        if (!await _repository.ExistsAsync(id)) return false;
        await _repository.DeleteAsync(id);
        return true;
    }

    public async Task<IEnumerable<ContactDto>> GetAllAsync()
    {
        var data = await _repository.GetAllAsync();
        return _mapper.Map<IEnumerable<ContactDto>>(data);
    }

    public async Task<ContactDto?> GetByIdAsync(int id)
    {
        var entity = await _repository.GetByIdAsync(id);
        return entity == null ? null : _mapper.Map<ContactDto>(entity);
    }

    public async Task<bool> UpdateAsync(int id, ContactUpdateDto dto)
    {
        var entity = await _repository.GetByIdAsync(id);
        if (entity == null) return false;
        _mapper.Map(dto, entity);
        await _repository.UpdateAsync(entity);
        return true;
    }
}

