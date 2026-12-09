namespace GameApi.DTOs;

public class CharacterResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int ClassId { get; set; }
    public string ClassName { get; set; } = string.Empty;
    public int Level { get; set; }
    public int Hp { get; set; }
    public int Attack { get; set; }
    public int Defense { get; set; }
    public int AccountId { get; set; }
    public string OwnerUsername { get; set; } = string.Empty;
}

public class CharacterList
{
    public CharacterResponse[] Items { get; set; } = Array.Empty<CharacterResponse>();
}
