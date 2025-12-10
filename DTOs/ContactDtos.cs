namespace InvestorFunding_Project.DTOs;

public record ContactDto(int Id, string Name, string Email, string Phone, string Company, DateTime CreatedAt);
public record ContactCreateDto(string Name, string Email, string Phone, string Company);
public record ContactUpdateDto(string Name, string Email, string Phone, string Company);

