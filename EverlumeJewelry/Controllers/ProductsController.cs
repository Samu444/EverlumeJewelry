using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using static System.Net.WebRequestMethods;


namespace EverlumeJewelry.Controllers
{
    public class ProductsController : Controller
    {
        // GET: Products with optional category and collection filtering
        public IActionResult Index(string category = null, string collection = null)
        {
            // Get all products
            var products = GetAllProducts();

            // Filter by category if specified
            if (!string.IsNullOrEmpty(category))
            {
                products = products.Where(p => p.Category == category).ToList();
            }

            // Filter by collection if specified
            if (!string.IsNullOrEmpty(collection))
            {
                products = FilterByCollection(products, collection);
            }

            ViewBag.Categories = GetCategories();
            ViewBag.SelectedCategory = category;
            ViewBag.SelectedCollection = collection;

            return View(products);
        }

        // GET: Products/Details/5
        public IActionResult Details(int id)
        {
            var product = GetAllProducts().FirstOrDefault(p => p.Id == id);

            if (product == null)
            {
                return RedirectToAction("Index");
            }

            return View(product);
        }

        // POST: Products/AddToCart
        [HttpPost]
        public IActionResult AddToCart(int productId, int quantity = 1)
        {
            return Json(new
            {
                success = true,
                message = "Product added to cart",
                cartCount = quantity
            });
        }

        // Helper method to get all products
        private List<Product> GetAllProducts()
        {
            return new List<Product>
    {
        // ===== BRIDAL COLLECTION =====
        new Product {
            Id = 1,
            Name = "Eternal Diamond Engagement Ring",
            Price = 59999.99m,
            OriginalPrice = 69999.99m,
            Category = "Rings",
            Material = "Platinum & Diamond",
            Description = "Exquisite engagement ring with 2-carat center diamond, handcrafted by master jewelers",
            ImageUrl = "https://images.unsplash.com/photo-1605100804763-247f67b3557e?w=800",
            IsFeatured = true,
            IsOnSale = true
        },
        new Product {
            Id = 3,
            Name = "Pearl Bridal Necklace",
            Price = 17999.99m,
            OriginalPrice = 1199.99m,
            Category = "Necklaces",
            Material = "Pearl & Silver",
            Description = "Elegant pearl necklace for wedding day with sterling silver chain",
            ImageUrl = "https://images.unsplash.com/photo-1515562141207-7a88fb7ce338?w=800&fit=crop",
            IsFeatured = false,
            IsOnSale = true
        },
        
        // ===== MODERN CLASSICS COLLECTION =====
        new Product {
            Id = 4,
            Name = "Classic Gold Hoop Earrings",
            Price = 5999.99m,
            Category = "Earrings",
            Material = "14K Gold",
            Description = "Timeless gold hoop earrings in three sizes, perfect for everyday wear",
            ImageUrl = "https://images.unsplash.com/photo-1617038260897-41a1f14a8ca0?w=800&fit=crop&crop=faces",
            IsFeatured = true,
            IsOnSale = false
        },
        new Product {
            Id = 5,
            Name = "Modern Silver Bangle",
            Price = 4999.99m,
            Category = "Bracelets",
            Material = "Sterling Silver",
            Description = "Contemporary silver bangle with geometric cutout design",
            ImageUrl = "https://images.unsplash.com/photo-1573408301185-9146fe634ad0?w=600",
            IsFeatured = true,
            IsOnSale = false
        },
        new Product {
            Id = 6,
            Name = "Gold Chain Necklace",
            Price = 3999.99m,
            Category = "Necklaces",
            Material = "18K Gold",
            Description = "Simple gold chain necklace with adjustable length 16-18 inches",
            ImageUrl = "https://images.unsplash.com/photo-1599643478518-a784e5dc4c8f?w=500&fit=crop",
            IsFeatured = true,
            IsOnSale = false
        },
        
        // ===== SIGNATURE COLLECTION =====
        new Product {
            Id = 7,
            Name = "Signature Solitaire Ring",
            Price = 2999.99m,
            Category = "Rings",
            Material = "Platinum & Diamond",
            Description = "Iconic solitaire diamond ring with four-prong setting",
            ImageUrl = "https://images.unsplash.com/photo-1603561596112-0a132b757442?w=800&fit=crop",
            IsFeatured = false,
            IsOnSale = false
        },
        new Product {
            Id = 8,
            Name = "Art Deco Cocktail Ring",
            Price = 1999.99m,
            OriginalPrice = 2099.99m,
            Category = "Rings",
            Material = "Gold & Sapphire",
            Description = "Vintage-inspired art deco ring with geometric sapphire center",
            ImageUrl = "https://images.unsplash.com/photo-1606800052052-a08af7148866?w=800",
            IsFeatured = true,
            IsOnSale = true
        },
        
        // ===== HERITAGE COLLECTION =====
        new Product {
            Id = 9,
            Name = "Victorian Locket Necklace",
            Price = 1299.99m,
            Category = "Necklaces",
            Material = "Gold & Crystal",
            Description = "Vintage Victorian-style locket with intricate filigree work",
            ImageUrl = "https://images.unsplash.com/photo-1602173574767-37ac01994b2a?w=800&fit=crop",
            IsFeatured = false,
            IsOnSale = false
        },
        new Product {
            Id = 10,
            Name = "Heritage Cuff Bracelet",
            Price = 899.99m,
            Category = "Bracelets",
            Material = "Sterling Silver",
            Description = "Vintage-inspired cuff bracelet with hand-engraved motifs",
            ImageUrl = "https://images.unsplash.com/photo-1611591437281-460bfbe1220a?w=800&fit=crop",
            IsFeatured = true,
            IsOnSale = false
        },
        
        // ===== NEW UNIQUE PRODUCTS =====
        new Product {
            Id = 12,
            Name = "Celestial Star Necklace",
            Price = 749.99m,
            Category = "Necklaces",
            Material = "Gold & Diamond",
            Description = "Delicate star pendant necklace with single diamond accent",
            ImageUrl = "https://images.unsplash.com/photo-1599643477877-530eb83abc8e?w=800&fit=crop&crop=faces",
            IsFeatured = false,
            IsOnSale = false
        },
        new Product {
            Id = 13,
            Name = "Crystal Drop Earrings",
            Price = 449.99m,
            Category = "Earrings",
            Material = "Crystal & Silver",
            Description = "Elegant crystal drop earrings with sterling silver findings",
            ImageUrl = "https://images.unsplash.com/photo-1535632066927-ab7c9ab60908?w=800&fit=crop",
            IsFeatured = true,
            IsOnSale = false
        },
        new Product {
            Id = 18,
            Name = "Rose Gold Chain Bracelet",
            Price = 549.99m,
            Category = "Bracelets",
            Material = "Rose Gold",
            Description = "Delicate rose gold chain bracelet with lobster clasp",
            ImageUrl = "https://images.unsplash.com/photo-1596944924616-7b38e7cfac36?w=800&fit=crop&crop=center",
            IsFeatured = false,
            IsOnSale = false
        }
    };
        }

        // Helper method to get categories
        private List<string> GetCategories()
        {
            return new List<string> { "Rings", "Necklaces", "Earrings", "Bracelets" };
        }

        // Helper method to filter by collection
        private List<Product> FilterByCollection(List<Product> products, string collection)
        {
            return collection switch
            {
                // Bridal collection: Wedding/engagement items
                "bridal" => products.Where(p =>
                    p.Name.Contains("Bridal") ||
                    p.Name.Contains("Wedding") ||
                    p.Name.Contains("Engagement") ||
                    p.Name.Contains("Eternity") ||
                    p.Id <= 3).ToList(), // First 3 products are bridal

                // Modern classics: Simple, elegant designs
                "modern-classics" => products.Where(p =>
                    p.Category == "Earrings" ||
                    p.Category == "Bracelets" ||
                    p.Name.Contains("Classic") ||
                    p.Name.Contains("Modern") ||
                    p.Name.Contains("Simple") ||
                    p.Name.Contains("Chain") ||
                    (p.Id >= 4 && p.Id <= 6) || // Modern classics products
                    p.Id == 13 || p.Id == 16 || p.Id == 18).ToList(),

                // Heritage pieces: Vintage-inspired items
                "heritage" => products.Where(p =>
                    p.Category == "Rings" ||
                    p.Category == "Bracelets" ||
                    p.Name.Contains("Victorian") ||
                    p.Name.Contains("Art Deco") ||
                    p.Name.Contains("Heritage") ||
                    p.Name.Contains("Vintage") ||
                    p.Id == 8 || p.Id == 9 || p.Id == 10).ToList(),

                // Default: return all products
                _ => products
            };
        }

        // Simple Product class
        public class Product
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string Description { get; set; }
            public decimal Price { get; set; }
            public decimal? OriginalPrice { get; set; }
            public string Category { get; set; }
            public string Material { get; set; }
            public bool IsFeatured { get; set; }
            public bool IsOnSale { get; set; }
            public string ImageUrl { get; set; }
        }
    }
}