using Microsoft.AspNetCore.Mvc;

namespace EverlumeJewelry.Controllers
{
    public class CollectionsController : Controller
    {
        public IActionResult Index()
        {
            // Collection data - each collection links to specific categories
            var collections = new[]
            {
            new {
                Id = 1,
                Name = "Signature Collection",
                Description = "Our most iconic and timeless pieces",
                ImageUrl = "https://images.unsplash.com/photo-1535632066927-ab7c9ab60908?w=800&fit=crop",
                ProductCount = 12,
                Link = "/Products?category=Rings"
            },
            new {
                Id = 2,
                Name = "Bridal Collection",
                Description = "Exquisite engagement and wedding jewelry",
                ImageUrl = "https://images.unsplash.com/photo-1589674781759-c21c7a334b89?w=800&fit=crop", // FIXED
                ProductCount = 8,
                Link = "/Products?collection=bridal"
            },
            new {
                Id = 3,
                Name = "Modern Classics",
                Description = "Contemporary designs with timeless appeal",
                ImageUrl = "https://images.unsplash.com/photo-1599643478518-a784e5dc4c8f?w=800&fit=crop",
                ProductCount = 14,
                Link = "/Products?collection=modern-classics"
            },
            new {
                Id = 4,
                Name = "Heritage Pieces",
                Description = "Vintage-inspired designs with modern craftsmanship",
                ImageUrl = "https://images.unsplash.com/photo-1602173574767-37ac01994b2a?w=800&fit=crop",
                ProductCount = 7,
                Link = "/Products?collection=heritage"
            }
        };

            return View(collections);
        }
    }
}