using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CareLink.Data.Entities;

/// <summary>
/// Many-to-Many relationship between Customers and Categories
/// </summary>
[Table("CustomerCategoryLinks")]
[Index(nameof(CustomerId), nameof(CategoryId), IsUnique = true)]
[Index(nameof(CreationDate))]
public class CustomerCategoryLink
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int CustomerId { get; set; }

    [Required]
    public int CategoryId { get; set; }

    [Required]
    public DateTime CreationDate { get; set; }

    // Navigation properties
    [ForeignKey(nameof(CustomerId))]
    [DeleteBehavior(DeleteBehavior.Cascade)]
    public Customer Customer { get; set; } = null!;

    [ForeignKey(nameof(CategoryId))]
    [DeleteBehavior(DeleteBehavior.Cascade)]
    public Category Category { get; set; } = null!;
}
