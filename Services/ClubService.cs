using AutoMapper;
using InvestorFunding_Project.DTOs;
using InvestorFunding_Project.Models;
using InvestorFunding_Project.Repositories;

namespace InvestorFunding_Project.Services;

public class ClubService : IClubService
{
    private readonly IGenericRepository<Club> _repository;
    private readonly IMapper _mapper;

    public ClubService(IGenericRepository<Club> repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<ClubDto> CreateAsync(ClubCreateDto dto)
    {
        var entity = _mapper.Map<Club>(dto);
        await _repository.AddAsync(entity);
        return _mapper.Map<ClubDto>(entity);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        if (!await _repository.ExistsAsync(id)) return false;
        await _repository.DeleteAsync(id);
        return true;
    }

    public async Task<IEnumerable<ClubDto>> GetAllAsync()
    {
        var data = await _repository.GetAllAsync();
        return _mapper.Map<IEnumerable<ClubDto>>(data);
    }

    public async Task<ClubDto?> GetByIdAsync(int id)
    {
        var entity = await _repository.GetByIdAsync(id);
        return entity == null ? null : _mapper.Map<ClubDto>(entity);
    }

    public async Task<bool> UpdateAsync(int id, ClubUpdateDto dto)
    {
        var entity = await _repository.GetByIdAsync(id);
        if (entity == null) return false;
        _mapper.Map(dto, entity);
        await _repository.UpdateAsync(entity);
        return true;
    }
}

