namespace GameApi.DTOs;

public class AccountResponse
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string AccountCode { get; set; } = string.Empty;
}
