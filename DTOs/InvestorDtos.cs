namespace InvestorFunding_Project.DTOs;

public record InvestorDto(int Id, string Name, string Email, string Phone, string Country, DateTime CreatedAt);
public record InvestorCreateDto(string Name, string Email, string Phone, string Country);
public record InvestorUpdateDto(string Name, string Email, string Phone, string Country);

