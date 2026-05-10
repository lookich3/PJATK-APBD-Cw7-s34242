using System.ComponentModel.DataAnnotations;

namespace WebApplication14.DTOs;

public record CreatePcRequest(
    [Required]
    [MaxLength(50)]
    string Name,

    [Range(0.01, float.MaxValue)]
    float Weight,

    [Range(0, int.MaxValue)]
    int Warranty,

    DateTime CreatedAt,

    [Range(0, int.MaxValue)]
    int Stock
);