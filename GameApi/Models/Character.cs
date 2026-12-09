namespace GameApi.Models;

public class Character
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int ClassId { get; set; }
    public CharacterClass? Class { get; set; }
    public int Level { get; set; }
    public int Hp { get; set; }
    public int Attack { get; set; }
    public int Defense { get; set; }
    public DateTime CreatedAt { get; set; }
    public int AccountId { get; set; }
    public Account? Account { get; set; }
}
