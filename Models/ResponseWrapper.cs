namespace InvestorFunding_Project.Models;

public class ResponseWrapper
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public object? Data { get; set; }

    public static ResponseWrapper Ok(object? data, string message = "Success") =>
        new() { Success = true, Message = message, Data = data };

    public static ResponseWrapper Fail(string message) =>
        new() { Success = false, Message = message };
}

