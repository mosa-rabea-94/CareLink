using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CareLink.Data.Entities;

[Table("Categories")]
[Index(nameof(Name))]
[Index(nameof(CategoryTypeId))]
public class Category
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [Required]
    public int CategoryTypeId { get; set; }

    // Navigation properties
    [ForeignKey(nameof(CategoryTypeId))]
    [DeleteBehavior(DeleteBehavior.Restrict)]
    public CategoryType CategoryType { get; set; } = null!;

    public ICollection<CustomerCategoryLink> CustomerCategoryLinks { get; set; } = new List<CustomerCategoryLink>();
}
