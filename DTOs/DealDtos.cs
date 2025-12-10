namespace InvestorFunding_Project.DTOs;

public record DealDto(int Id, string Title, string Description, decimal Amount, string Stage, DateTime CreatedAt);
public record DealCreateDto(string Title, string Description, decimal Amount, string Stage);
public record DealUpdateDto(string Title, string Description, decimal Amount, string Stage);

