namespace GameApi.DTOs;

public class AccountDto
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string AccountCode { get; set; } = string.Empty;
    public int Balance { get; set; }
    public int CharacterCount { get; set; }
    public DateTime CreatedAt { get; set; }
}
