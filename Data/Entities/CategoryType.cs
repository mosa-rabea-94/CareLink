using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CareLink.Data.Entities;

[Table("CategoryTypes")]
[Index(nameof(Name), IsUnique = true)]
public class CategoryType
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    // Navigation properties
    public ICollection<Category> Categories { get; set; } = new List<Category>();
}
