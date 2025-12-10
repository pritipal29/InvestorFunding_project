using AutoMapper;
using InvestorFunding_Project.DTOs;
using InvestorFunding_Project.Models;
using InvestorFunding_Project.Repositories;

namespace InvestorFunding_Project.Services;

public class PitchService : IPitchService
{
    private readonly IGenericRepository<Pitch> _repository;
    private readonly IMapper _mapper;

    public PitchService(IGenericRepository<Pitch> repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<PitchDto> CreateAsync(PitchCreateDto dto)
    {
        var entity = _mapper.Map<Pitch>(dto);
        await _repository.AddAsync(entity);
        return _mapper.Map<PitchDto>(entity);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        if (!await _repository.ExistsAsync(id)) return false;
        await _repository.DeleteAsync(id);
        return true;
    }

    public async Task<IEnumerable<PitchDto>> GetAllAsync()
    {
        var data = await _repository.GetAllAsync();
        return _mapper.Map<IEnumerable<PitchDto>>(data);
    }

    public async Task<PitchDto?> GetByIdAsync(int id)
    {
        var entity = await _repository.GetByIdAsync(id);
        return entity == null ? null : _mapper.Map<PitchDto>(entity);
    }

    public async Task<bool> UpdateAsync(int id, PitchUpdateDto dto)
    {
        var entity = await _repository.GetByIdAsync(id);
        if (entity == null) return false;
        _mapper.Map(dto, entity);
        await _repository.UpdateAsync(entity);
        return true;
    }
}

