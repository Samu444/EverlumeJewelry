using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EverlumeJewelry.Models
{
    public class Order
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        public int UserId { get; set; }
        
        [Required]
        [MaxLength(50)]
        public string OrderNumber { get; set; } = string.Empty;
        
        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }
        
        [Required]
        [MaxLength(20)]
        public string Status { get; set; } = "Pending";
        
        // Billing Information
        [Required]
        [MaxLength(100)]
        public string BillingFullName { get; set; } = string.Empty;
        
        [Required]
        [MaxLength(200)]
        public string BillingAddress { get; set; } = string.Empty;
        
        [MaxLength(100)]
        public string? BillingAddress2 { get; set; }
        
        [Required]
        [MaxLength(50)]
        public string BillingCity { get; set; } = string.Empty;
        
        [Required]
        [MaxLength(50)]
        public string BillingState { get; set; } = string.Empty;
        
        [Required]
        [MaxLength(20)]
        public string BillingZipCode { get; set; } = string.Empty;
        
        [Required]
        [MaxLength(50)]
        public string BillingCountry { get; set; } = string.Empty;
        
        [Required]
        [MaxLength(100)]
        [EmailAddress]
        public string BillingEmail { get; set; } = string.Empty;
        
        [Required]
        [MaxLength(20)]
        public string BillingPhone { get; set; } = string.Empty;
        
        // Shipping Information
        [Required]
        [MaxLength(100)]
        public string ShippingFullName { get; set; } = string.Empty;
        
        [Required]
        [MaxLength(200)]
        public string ShippingAddress { get; set; } = string.Empty;
        
        [MaxLength(100)]
        public string? ShippingAddress2 { get; set; }
        
        [Required]
        [MaxLength(50)]
        public string ShippingCity { get; set; } = string.Empty;
        
        [Required]
        [MaxLength(50)]
        public string ShippingState { get; set; } = string.Empty;
        
        [Required]
        [MaxLength(20)]
        public string ShippingZipCode { get; set; } = string.Empty;
        
        [Required]
        [MaxLength(50)]
        public string ShippingCountry { get; set; } = string.Empty;
        
        // Payment
        [MaxLength(50)]
        public string? PaymentMethod { get; set; }
        
        public bool PaymentCompleted { get; set; } = false;
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public DateTime? EstimatedDeliveryDate { get; set; }
        
        [ForeignKey("UserId")]
        public virtual User? User { get; set; }
        
        public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}