using System.ComponentModel.DataAnnotations;

namespace GameApi.DTOs;

public class CreateTopupRequest
{
    [Required]
    public int PackageId { get; set; }
}
