using System.ComponentModel.DataAnnotations;

namespace GameApi.DTOs;

public class CreateCharacterRequest
{
    [Required]
    [StringLength(50, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [Required]
    public int ClassId { get; set; }
}
