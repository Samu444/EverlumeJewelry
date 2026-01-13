using System.ComponentModel.DataAnnotations;

namespace EverlumeJewelry.DTOs
{
    // Request DTOs
    public class CreateOrderRequest
    {
        [Required]
        public string BillingFullName { get; set; } = string.Empty;
        
        [Required]
        public string BillingAddress { get; set; } = string.Empty;
        
        public string? BillingAddress2 { get; set; }
        
        [Required]
        public string BillingCity { get; set; } = string.Empty;
        
        [Required]
        public string BillingState { get; set; } = string.Empty;
        
        [Required]
        public string BillingZipCode { get; set; } = string.Empty;
        
        [Required]
        public string BillingCountry { get; set; } = string.Empty;
        
        [Required]
        [EmailAddress]
        public string BillingEmail { get; set; } = string.Empty;
        
        [Required]
        public string BillingPhone { get; set; } = string.Empty;
        
        [Required]
        public string ShippingFullName { get; set; } = string.Empty;
        
        [Required]
        public string ShippingAddress { get; set; } = string.Empty;
        
        public string? ShippingAddress2 { get; set; }
        
        [Required]
        public string ShippingCity { get; set; } = string.Empty;
        
        [Required]
        public string ShippingState { get; set; } = string.Empty;
        
        [Required]
        public string ShippingZipCode { get; set; } = string.Empty;
        
        [Required]
        public string ShippingCountry { get; set; } = string.Empty;
        
        public string? PaymentMethod { get; set; } = "Card";

        public bool SameAsBilling { get; set; } = true;
        
        public List<OrderItemDto> Items { get; set; } = new();
    }

    public class OrderItemDto
    {
        [Required]
        public int ProductId { get; set; }
        
        [Required]
        public string ProductName { get; set; } = string.Empty;
        
        public string? ProductDescription { get; set; }
        
        [Required]
        [Range(0.01, double.MaxValue)]
        public decimal UnitPrice { get; set; }
        
        [Required]
        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }
        
        public string? Size { get; set; }
        public string? Material { get; set; }
        public string? Color { get; set; }
        public string? ImageUrl { get; set; }
    }

    // Response DTOs
    public class OrderResponse
    {
        public int Id { get; set; }
        public string OrderNumber { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime? EstimatedDeliveryDate { get; set; }
        public List<OrderItemResponse> Items { get; set; } = new();
        
        // Billing Info
        public string BillingFullName { get; set; } = string.Empty;
        public string BillingAddress { get; set; } = string.Empty;
        public string? BillingAddress2 { get; set; }
        public string BillingCity { get; set; } = string.Empty;
        public string BillingState { get; set; } = string.Empty;
        public string BillingZipCode { get; set; } = string.Empty;
        public string BillingCountry { get; set; } = string.Empty;
        public string BillingEmail { get; set; } = string.Empty;
        public string BillingPhone { get; set; } = string.Empty;
        
        // Shipping Info
        public string ShippingFullName { get; set; } = string.Empty;
        public string ShippingAddress { get; set; } = string.Empty;
        public string? ShippingAddress2 { get; set; }
        public string ShippingCity { get; set; } = string.Empty;
        public string ShippingState { get; set; } = string.Empty;
        public string ShippingZipCode { get; set; } = string.Empty;
        public string ShippingCountry { get; set; } = string.Empty;
    }

    public class OrderItemResponse
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string? ProductDescription { get; set; }
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public decimal TotalPrice { get; set; }
        public string? Size { get; set; }
        public string? Material { get; set; }
        public string? Color { get; set; }
        public string? ImageUrl { get; set; }
    }

    public class OrderListResponse
    {
        public List<OrderResponse> Orders { get; set; } = new();
        public int TotalCount { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalPages { get; set; }
    }

    public class UpdateOrderStatusRequest
    {
        [Required]
        public string Status { get; set; } = string.Empty;
    }
}
