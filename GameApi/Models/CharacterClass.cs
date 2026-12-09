namespace GameApi.Models;

public class CharacterClass
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int BaseHp { get; set; }
    public int BaseAttack { get; set; }
    public int BaseDefense { get; set; }
    public int HpPerLevel { get; set; }
    public int AttackPerLevel { get; set; }
    public int DefensePerLevel { get; set; }
    public List<Character> Characters { get; set; } = new();
}
