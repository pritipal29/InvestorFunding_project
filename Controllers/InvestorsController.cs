using InvestorFunding_Project.DTOs;
using InvestorFunding_Project.Models;
using InvestorFunding_Project.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InvestorFunding_Project.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class InvestorsController : ControllerBase
{
    private readonly IInvestorService _service;

    public InvestorsController(IInvestorService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var data = await _service.GetAllAsync();
        return Ok(ResponseWrapper.Ok(data));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _service.GetByIdAsync(id);
        return result == null
            ? NotFound(ResponseWrapper.Fail("Investor not found"))
            : Ok(ResponseWrapper.Ok(result));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] InvestorCreateDto dto)
    {
        var created = await _service.CreateAsync(dto);
        return Ok(ResponseWrapper.Ok(created, "Investor created"));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] InvestorUpdateDto dto)
    {
        var updated = await _service.UpdateAsync(id, dto);
        return updated
            ? Ok(ResponseWrapper.Ok(null, "Investor updated"))
            : NotFound(ResponseWrapper.Fail("Investor not found"));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _service.DeleteAsync(id);
        return deleted
            ? Ok(ResponseWrapper.Ok(null, "Investor deleted"))
            : NotFound(ResponseWrapper.Fail("Investor not found"));
    }
}

