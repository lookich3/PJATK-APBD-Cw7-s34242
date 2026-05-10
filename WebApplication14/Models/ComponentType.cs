using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication14.Models;

[Table("ComponentTypes")]
public class ComponentType
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(30)]
    [Column(TypeName = "nvarchar(30)")]
    public string Abbreviation { get; set; } = null!;

    [Required]
    [MaxLength(150)]
    [Column(TypeName = "nvarchar(150)")]
    public string Name { get; set; } = null!;

    public ICollection<Component> Components { get; set; } = new List<Component>();
}