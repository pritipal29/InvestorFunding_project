namespace InvestorFunding_Project.DTOs;

public record ClubDto(int Id, string Name, string Description, DateTime CreatedAt);
public record ClubCreateDto(string Name, string Description);
public record ClubUpdateDto(string Name, string Description);

