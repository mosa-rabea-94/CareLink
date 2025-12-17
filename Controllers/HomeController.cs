using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using AspnetCoreMvcFull.Models;
using CareLink.Repositories.Interfaces;

namespace AspnetCoreMvcFull.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly IUnitOfWork _unitOfWork;

    public HomeController(ILogger<HomeController> logger, IUnitOfWork unitOfWork)
    {
        _logger = logger;
        _unitOfWork = unitOfWork;
    }

    public async Task<IActionResult> Index()
    {
        var customers = await _unitOfWork.Customers.GetAllAsync();
        var categories = await _unitOfWork.Categories.GetAllAsync();
        var links = await _unitOfWork.CustomerCategoryLinks.GetAllAsync();

        ViewBag.TotalCustomers = customers.Count();
        ViewBag.TotalCategories = categories.Count();
        ViewBag.TotalLinks = links.Count();
        ViewBag.ActiveCustomers = customers.Count(); // You can add logic for active customers

        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
