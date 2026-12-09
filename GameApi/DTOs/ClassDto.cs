namespace GameApi.DTOs;

public class ClassDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int BaseHp { get; set; }
    public int BaseAttack { get; set; }
    public int BaseDefense { get; set; }
    public int HpPerLevel { get; set; }
    public int AttackPerLevel { get; set; }
    public int DefensePerLevel { get; set; }
}

public class ClassList
{
    public ClassDto[] Items { get; set; } = Array.Empty<ClassDto>();
}
