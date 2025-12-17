using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CareLink.Data.Entities;

[Table("CustomerTypes")]
[Index(nameof(Name), IsUnique = true)]
public class CustomerType
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    // Navigation properties
    public ICollection<Customer> Customers { get; set; } = new List<Customer>();
}
