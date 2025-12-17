using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace CareLink.ViewModels.Customers;

public class CustomerEditViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Full Name is required")]
    [StringLength(200, ErrorMessage = "Full Name cannot exceed 200 characters")]
    [Display(Name = "Full Name")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Customer Type is required")]
    [Display(Name = "Customer Type")]
    public int CustomerTypeId { get; set; }

    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Invalid email address")]
    [StringLength(200, ErrorMessage = "Email cannot exceed 200 characters")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Phone is required")]
    [Phone(ErrorMessage = "Invalid phone number")]
    [StringLength(20, ErrorMessage = "Phone cannot exceed 20 characters")]
    public string Phone { get; set; } = string.Empty;

    [Required(ErrorMessage = "Age is required")]
    [Range(1, 150, ErrorMessage = "Age must be between 1 and 150")]
    public int Age { get; set; }

    [Required(ErrorMessage = "Gender is required")]
    [Display(Name = "Gender")]
    public int GenderId { get; set; }

    [Display(Name = "Creation Date")]
    public DateTime CreationDate { get; set; }

    // SelectLists for dropdowns
    public IEnumerable<SelectListItem> Genders { get; set; } = new List<SelectListItem>();
    public IEnumerable<SelectListItem> CustomerTypes { get; set; } = new List<SelectListItem>();
}
