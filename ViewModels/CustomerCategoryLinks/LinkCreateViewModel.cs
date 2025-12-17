using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace CareLink.ViewModels.CustomerCategoryLinks;

public class LinkCreateViewModel
{
    [Required(ErrorMessage = "Customer is required")]
    [Display(Name = "Customer")]
    public int CustomerId { get; set; }

    [Required(ErrorMessage = "At least one category is required")]
    [Display(Name = "Categories")]
    public List<int> CategoryIds { get; set; } = new();

    // SelectLists for dropdowns
    public IEnumerable<SelectListItem> Customers { get; set; } = new List<SelectListItem>();
    public IEnumerable<SelectListItem> Categories { get; set; } = new List<SelectListItem>();
}
