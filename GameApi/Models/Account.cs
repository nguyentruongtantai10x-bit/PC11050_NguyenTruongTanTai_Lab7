namespace GameApi.Models;

public class Account
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string AccountCode { get; set; } = string.Empty;
    public int Balance { get; set; }
    public DateTime CreatedAt { get; set; }
    public int RoleId { get; set; }
    public Role? Role { get; set; }
    public List<Character> Characters { get; set; } = new();
    public List<TopupOrder> TopupOrders { get; set; } = new();
    public List<TopupOrder> ProcessedTopups { get; set; } = new();
}
