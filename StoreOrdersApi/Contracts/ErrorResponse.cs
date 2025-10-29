namespace StoreOrdersApi.Contracts;

public class ErrorResponse
{
    public string Code { get; set; } = "Error";
    public string Message { get; set; } = string.Empty;
    public string? Details { get; set; }
}