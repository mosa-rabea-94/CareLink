using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CareLink.Data.Entities;

[Table("Customers")]
[Index(nameof(Email))]
[Index(nameof(Phone))]
[Index(nameof(CustomerTypeId))]
[Index(nameof(GenderId))]
[Index(nameof(CreationDate))]
public class Customer
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(200)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    public int CustomerTypeId { get; set; }

    [Required]
    [MaxLength(200)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [MaxLength(20)]
    public string Phone { get; set; } = string.Empty;

    [Required]
    public int Age { get; set; }

    [Required]
    public int GenderId { get; set; }

    [Required]
    public DateTime CreationDate { get; set; }

    // Navigation properties
    [ForeignKey(nameof(CustomerTypeId))]
    [DeleteBehavior(DeleteBehavior.Restrict)]
    public CustomerType CustomerType { get; set; } = null!;

    [ForeignKey(nameof(GenderId))]
    [DeleteBehavior(DeleteBehavior.Restrict)]
    public Gender Gender { get; set; } = null!;

    public ICollection<CustomerCategoryLink> CustomerCategoryLinks { get; set; } = new List<CustomerCategoryLink>();
}
