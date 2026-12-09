namespace GameApi.DTOs;

public class TopupOrderDto
{
    public int Id { get; set; }
    public int PackageId { get; set; }
    public string PackageName { get; set; } = string.Empty;
    public int Amount { get; set; }
    public int XuReceived { get; set; }
    public string TransferContent { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string? Note { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? ProcessedAt { get; set; }
    public int AccountId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string AccountCode { get; set; } = string.Empty;
}

public class TopupOrderList
{
    public TopupOrderDto[] Items { get; set; } = Array.Empty<TopupOrderDto>();
}
