using System.ComponentModel.DataAnnotations;

namespace GameApi.DTOs;

public class RejectRequest
{
    [Required]
    [StringLength(255, MinimumLength = 3)]
    public string Note { get; set; } = string.Empty;
}
