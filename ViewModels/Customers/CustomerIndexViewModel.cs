using System.ComponentModel.DataAnnotations;

namespace CareLink.ViewModels.Customers;

public class CustomerIndexViewModel
{
    public int Id { get; set; }

    [Display(Name = "Full Name")]
    public string FullName { get; set; } = string.Empty;

    [Display(Name = "Customer Type")]
    public string CustomerTypeName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string Phone { get; set; } = string.Empty;

    public int Age { get; set; }

    [Display(Name = "Gender")]
    public string GenderName { get; set; } = string.Empty;

    [Display(Name = "Creation Date")]
    public DateTime CreationDate { get; set; }

    [Display(Name = "Linked Categories")]
    public int LinkedCategoriesCount { get; set; }
}
