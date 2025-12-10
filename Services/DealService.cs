using AutoMapper;
using InvestorFunding_Project.DTOs;
using InvestorFunding_Project.Models;
using InvestorFunding_Project.Repositories;

namespace InvestorFunding_Project.Services;

public class DealService : IDealService
{
    private readonly IGenericRepository<Deal> _repository;
    private readonly IMapper _mapper;

    public DealService(IGenericRepository<Deal> repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<DealDto> CreateAsync(DealCreateDto dto)
    {
        var entity = _mapper.Map<Deal>(dto);
        await _repository.AddAsync(entity);
        return _mapper.Map<DealDto>(entity);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        if (!await _repository.ExistsAsync(id)) return false;
        await _repository.DeleteAsync(id);
        return true;
    }

    public async Task<IEnumerable<DealDto>> GetAllAsync()
    {
        var data = await _repository.GetAllAsync();
        return _mapper.Map<IEnumerable<DealDto>>(data);
    }

    public async Task<DealDto?> GetByIdAsync(int id)
    {
        var entity = await _repository.GetByIdAsync(id);
        return entity == null ? null : _mapper.Map<DealDto>(entity);
    }

    public async Task<bool> UpdateAsync(int id, DealUpdateDto dto)
    {
        var entity = await _repository.GetByIdAsync(id);
        if (entity == null) return false;
        _mapper.Map(dto, entity);
        await _repository.UpdateAsync(entity);
        return true;
    }
}

