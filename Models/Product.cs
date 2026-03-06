namespace CoreDiski.Web.Models;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string ClubOrCountry { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty; // Classic, Latest, All-Time Favorite
    public decimal Price { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
}
