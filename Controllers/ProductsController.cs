using CoreDiski.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace CoreDiski.Web.Controllers;

public class ProductsController : Controller
{
    private static readonly List<Product> Products =
    [
        new() { Id = 1, Name = "FC Barcelona 2010/11 Home", ClubOrCountry = "FC Barcelona", Category = "Classic", Price = 79.99m, ImageUrl = "/images/barca-2011-home.jpg" },
        new() { Id = 2, Name = "Arsenal 2024/25 Home", ClubOrCountry = "Arsenal", Category = "Latest", Price = 89.99m, ImageUrl = "/images/arsenal-2025-home.jpg" },
        new() { Id = 3, Name = "Brazil 2002 Home", ClubOrCountry = "Brazil", Category = "All-Time Favorite", Price = 84.99m, ImageUrl = "/images/brazil-2002-home.jpg" }
    ];

    public IActionResult Index(string? category)
    {
        var items = string.IsNullOrWhiteSpace(category)
            ? Products
            : Products.Where(p => p.Category.Equals(category, StringComparison.OrdinalIgnoreCase)).ToList();

        ViewBag.SelectedCategory = category;
        return View(items);
    }
}
