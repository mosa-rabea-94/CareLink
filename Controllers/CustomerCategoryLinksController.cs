using CareLink.Repositories.Interfaces;
using CareLink.ViewModels.CustomerCategoryLinks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CareLink.Controllers;

public class CustomerCategoryLinksController : Controller
{
    private readonly IUnitOfWork _unitOfWork;

    public CustomerCategoryLinksController(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    // GET: CustomerCategoryLinks
    public async Task<IActionResult> Index()
    {
        var links = await _unitOfWork.CustomerCategoryLinks.GetAllAsync();
        var linksWithDetails = new List<LinkIndexViewModel>();

        foreach (var link in links)
        {
            var customer = await _unitOfWork.Customers.GetByIdWithDetailsAsync(link.CustomerId);
            var category = await _unitOfWork.Categories.GetByIdWithDetailsAsync(link.CategoryId);

            if (customer != null && category != null)
            {
                linksWithDetails.Add(new LinkIndexViewModel
                {
                    Id = link.Id,
                    CustomerId = customer.Id,
                    CustomerName = customer.FullName,
                    CustomerTypeName = customer.CustomerType.Name,
                    CategoryId = category.Id,
                    CategoryName = category.Name,
                    CategoryTypeName = category.CategoryType.Name,
                    CreationDate = link.CreationDate
                });
            }
        }

        return View(linksWithDetails.OrderByDescending(l => l.CreationDate).ToList());
    }

    // GET: CustomerCategoryLinks/Create
    public async Task<IActionResult> Create()
    {
        var viewModel = new LinkCreateViewModel
        {
            Customers = await GetCustomerSelectListAsync(),
            Categories = await GetCategorySelectListAsync()
        };

        return View(viewModel);
    }

    // POST: CustomerCategoryLinks/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(LinkCreateViewModel viewModel)
    {
        if (ModelState.IsValid)
        {
            try
            {
                var addedCount = 0;
                var duplicateCount = 0;

                foreach (var categoryId in viewModel.CategoryIds)
                {
                    // Check if link already exists
                    var exists = await _unitOfWork.CustomerCategoryLinks.LinkExistsAsync(
                        viewModel.CustomerId, categoryId);

                    if (!exists)
                    {
                        var link = new Data.Entities.CustomerCategoryLink
                        {
                            CustomerId = viewModel.CustomerId,
                            CategoryId = categoryId,
                            CreationDate = DateTime.Now
                        };

                        await _unitOfWork.CustomerCategoryLinks.AddAsync(link);
                        addedCount++;
                    }
                    else
                    {
                        duplicateCount++;
                    }
                }

                await _unitOfWork.SaveChangesAsync();

                if (addedCount > 0)
                {
                    TempData["SuccessMessage"] = $"{addedCount} category link(s) created successfully!";
                }

                if (duplicateCount > 0)
                {
                    TempData["InfoMessage"] = $"{duplicateCount} link(s) already existed and were skipped.";
                }

                return RedirectToAction(nameof(Index));
            }
            catch (Exception)
            {
                ModelState.AddModelError("", "Unable to save changes. Try again.");
            }
        }

        viewModel.Customers = await GetCustomerSelectListAsync();
        viewModel.Categories = await GetCategorySelectListAsync();
        return View(viewModel);
    }

    // GET: CustomerCategoryLinks/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var link = await _unitOfWork.CustomerCategoryLinks.GetByIdAsync(id.Value);

        if (link == null)
        {
            return NotFound();
        }

        var customer = await _unitOfWork.Customers.GetByIdWithDetailsAsync(link.CustomerId);
        var category = await _unitOfWork.Categories.GetByIdWithDetailsAsync(link.CategoryId);

        var viewModel = new LinkIndexViewModel
        {
            Id = link.Id,
            CustomerId = customer!.Id,
            CustomerName = customer.FullName,
            CustomerTypeName = customer.CustomerType.Name,
            CategoryId = category!.Id,
            CategoryName = category.Name,
            CategoryTypeName = category.CategoryType.Name,
            CreationDate = link.CreationDate
        };

        return View(viewModel);
    }

    // POST: CustomerCategoryLinks/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            var link = await _unitOfWork.CustomerCategoryLinks.GetByIdAsync(id);

            if (link == null)
            {
                return NotFound();
            }

            _unitOfWork.CustomerCategoryLinks.Remove(link);
            await _unitOfWork.SaveChangesAsync();

            TempData["SuccessMessage"] = "Link removed successfully!";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception)
        {
            TempData["ErrorMessage"] = "Unable to remove link. Please try again.";
            return RedirectToAction(nameof(Delete), new { id });
        }
    }

    #region Helper Methods

    private async Task<IEnumerable<SelectListItem>> GetCustomerSelectListAsync()
    {
        var customers = await _unitOfWork.Customers.GetAllWithDetailsAsync();
        return customers.Select(c => new SelectListItem
        {
            Value = c.Id.ToString(),
            Text = $"{c.FullName} ({c.CustomerType.Name})"
        }).OrderBy(x => x.Text);
    }

    private async Task<IEnumerable<SelectListItem>> GetCategorySelectListAsync()
    {
        var categories = await _unitOfWork.Categories.GetAllWithDetailsAsync();
        return categories.Select(c => new SelectListItem
        {
            Value = c.Id.ToString(),
            Text = $"{c.Name} ({c.CategoryType.Name})"
        }).OrderBy(x => x.Text);
    }

    #endregion
}
