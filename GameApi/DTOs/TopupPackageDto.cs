namespace GameApi.DTOs;

public class TopupPackageDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Price { get; set; }
    public int Xu { get; set; }
    public int BonusXu { get; set; }
    public int TotalXu { get; set; }
}

public class TopupPackageList
{
    public TopupPackageDto[] Items { get; set; } = Array.Empty<TopupPackageDto>();
}
