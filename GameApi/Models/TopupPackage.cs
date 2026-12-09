namespace GameApi.Models;

public class TopupPackage
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Price { get; set; }
    public int Xu { get; set; }
    public int BonusXu { get; set; }
    public bool IsActive { get; set; }
    public List<TopupOrder> Orders { get; set; } = new();
}
