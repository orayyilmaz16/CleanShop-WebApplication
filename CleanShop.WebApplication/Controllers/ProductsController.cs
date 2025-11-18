// CleanShop.WebApplication/Controllers/ProductsController.cs
using CleanShop.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace CleanShop.WebApplication.Controllers;

public sealed class ProductsController : Controller
{
    private readonly IProductService _service;
    public ProductsController(IProductService service) => _service = service;

    public async Task<IActionResult> Index()
    {
        var products = await _service.GetAllAsync();
        return View(products);
    }

    public async Task<IActionResult> Details(Guid id)
    {
        var product = await _service.GetAsync(id);
        if (product is null) return NotFound();
        return View(product);
    }

    [HttpPost]
    public async Task<IActionResult> Create(string name, decimal price)
    {
        var id = await _service.CreateAsync(name, price);
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    public async Task<IActionResult> UpdatePrice(Guid id, decimal price)
    {
        await _service.UpdatePriceAsync(id, price);
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _service.DeleteAsync(id);
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Search(string query, CancellationToken ct)
    {
        var products = string.IsNullOrWhiteSpace(query)
            ? await _service.GetAllAsync(ct)
            : await _service.SearchByNameAsync(query, ct);

        return View(products); // Search.cshtml
    }


}
