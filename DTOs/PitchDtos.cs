namespace InvestorFunding_Project.DTOs;

public record PitchDto(int Id, string Title, string Summary, string VideoUrl, DateTime CreatedAt);
public record PitchCreateDto(string Title, string Summary, string VideoUrl);
public record PitchUpdateDto(string Title, string Summary, string VideoUrl);

