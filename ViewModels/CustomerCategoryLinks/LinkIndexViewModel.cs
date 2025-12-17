using System.ComponentModel.DataAnnotations;

namespace CareLink.ViewModels.CustomerCategoryLinks;

public class LinkIndexViewModel
{
    public int Id { get; set; }

    [Display(Name = "Customer")]
    public string CustomerName { get; set; } = string.Empty;

    [Display(Name = "Customer Type")]
    public string CustomerTypeName { get; set; } = string.Empty;

    [Display(Name = "Category")]
    public string CategoryName { get; set; } = string.Empty;

    [Display(Name = "Category Type")]
    public string CategoryTypeName { get; set; } = string.Empty;

    [Display(Name = "Linked Date")]
    public DateTime CreationDate { get; set; }

    public int CustomerId { get; set; }
    public int CategoryId { get; set; }
}
