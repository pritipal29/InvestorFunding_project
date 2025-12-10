using AutoMapper;
using InvestorFunding_Project.DTOs;
using InvestorFunding_Project.Models;
using InvestorFunding_Project.Repositories;

namespace InvestorFunding_Project.Services;

public class InvestorService : IInvestorService
{
    private readonly IGenericRepository<Investor> _repository;
    private readonly IMapper _mapper;

    public InvestorService(IGenericRepository<Investor> repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<InvestorDto> CreateAsync(InvestorCreateDto dto)
    {
        var entity = _mapper.Map<Investor>(dto);
        await _repository.AddAsync(entity);
        return _mapper.Map<InvestorDto>(entity);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        if (!await _repository.ExistsAsync(id)) return false;
        await _repository.DeleteAsync(id);
        return true;
    }

    public async Task<IEnumerable<InvestorDto>> GetAllAsync()
    {
        var data = await _repository.GetAllAsync();
        return _mapper.Map<IEnumerable<InvestorDto>>(data);
    }

    public async Task<InvestorDto?> GetByIdAsync(int id)
    {
        var entity = await _repository.GetByIdAsync(id);
        return entity == null ? null : _mapper.Map<InvestorDto>(entity);
    }

    public async Task<bool> UpdateAsync(int id, InvestorUpdateDto dto)
    {
        var entity = await _repository.GetByIdAsync(id);
        if (entity == null) return false;
        _mapper.Map(dto, entity);
        await _repository.UpdateAsync(entity);
        return true;
    }
}

