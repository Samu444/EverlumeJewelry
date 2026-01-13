using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EverlumeJewelry.Data;
using EverlumeJewelry.DTOs;
using EverlumeJewelry.Models;
using System.Security.Claims;

namespace EverlumeJewelry.Controllers.Api
{
    [Route("api/orders")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public OrderController(ApplicationDbContext context)
        {
            _context = context;
        }

        private int GetUserId()
        {
            var userIdStr = HttpContext.Session.GetString("UserId");
            return int.TryParse(userIdStr, out int userId) ? userId : 0;
        }

        private string GenerateOrderNumber()
        {
            return "ORD-" + DateTime.UtcNow.ToString("yyyyMMdd") + "-" + Guid.NewGuid().ToString().Substring(0, 8).ToUpper();
        }

        [HttpGet]
        public async Task<ActionResult<OrderListResponse>> GetOrders()
        {
            var userId = GetUserId();
            if (userId == 0)
                return Unauthorized(new { message = "Please login to view orders" });

            var orders = await _context.Orders
                .Include(o => o.OrderItems)
                .Where(o => o.UserId == userId)
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();

            var response = new OrderListResponse
            {
                Orders = orders.Select(o => new OrderResponse
                {
                    Id = o.Id,
                    OrderNumber = o.OrderNumber,
                    TotalAmount = o.TotalAmount,
                    Status = o.Status,
                    CreatedAt = o.CreatedAt,
                    EstimatedDeliveryDate = o.EstimatedDeliveryDate,
                    Items = o.OrderItems.Select(oi => new OrderItemResponse
                    {
                        ProductId = oi.ProductId,
                        ProductName = oi.ProductName,
                        UnitPrice = oi.UnitPrice,
                        Quantity = oi.Quantity,
                        TotalPrice = oi.UnitPrice * oi.Quantity,
                        ImageUrl = oi.ImageUrl
                    }).ToList(),
                    BillingFullName = o.BillingFullName,
                    BillingAddress = o.BillingAddress,
                    BillingCity = o.BillingCity,
                    BillingState = o.BillingState,
                    BillingZipCode = o.BillingZipCode,
                    BillingCountry = o.BillingCountry,
                    ShippingFullName = o.ShippingFullName,
                    ShippingAddress = o.ShippingAddress,
                    ShippingCity = o.ShippingCity,
                    ShippingState = o.ShippingState,
                    ShippingZipCode = o.ShippingZipCode,
                    ShippingCountry = o.ShippingCountry
                }).ToList()
            };

            return Ok(response);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<OrderResponse>> GetOrder(int id)
        {
            var userId = GetUserId();
            if (userId == 0)
                return Unauthorized(new { message = "Please login to view order" });

            var order = await _context.Orders
                .Include(o => o.OrderItems)
                .FirstOrDefaultAsync(o => o.Id == id && o.UserId == userId);

            if (order == null)
                return NotFound(new { message = "Order not found" });

            var response = new OrderResponse
            {
                Id = order.Id,
                OrderNumber = order.OrderNumber,
                TotalAmount = order.TotalAmount,
                Status = order.Status,
                CreatedAt = order.CreatedAt,
                EstimatedDeliveryDate = order.EstimatedDeliveryDate,
                Items = order.OrderItems.Select(oi => new OrderItemResponse
                {
                    ProductId = oi.ProductId,
                    ProductName = oi.ProductName,
                    UnitPrice = oi.UnitPrice,
                    Quantity = oi.Quantity,
                    TotalPrice = oi.UnitPrice * oi.Quantity,
                    ImageUrl = oi.ImageUrl
                }).ToList(),
                BillingFullName = order.BillingFullName,
                BillingAddress = order.BillingAddress,
                BillingCity = order.BillingCity,
                BillingState = order.BillingState,
                BillingZipCode = order.BillingZipCode,
                BillingCountry = order.BillingCountry,
                ShippingFullName = order.ShippingFullName,
                ShippingAddress = order.ShippingAddress,
                ShippingCity = order.ShippingCity,
                ShippingState = order.ShippingState,
                ShippingZipCode = order.ShippingZipCode,
                ShippingCountry = order.ShippingCountry
            };

            return Ok(response);
        }

        [HttpPost("create")]
        public async Task<ActionResult<OrderResponse>> CreateOrder(CreateOrderRequest request)
        {
            var userId = GetUserId();
            if (userId == 0)
                return Unauthorized(new { message = "Please login to create order" });

            // Get user cart items
            var cartItems = await _context.CartItems
                .Where(c => c.UserId == userId)
                .ToListAsync();

            if (!cartItems.Any())
                return BadRequest(new { message = "Your cart is empty" });

            // Calculate total
            var totalAmount = cartItems.Sum(c => c.Price * c.Quantity);

            // Create order
            var order = new Order
            {
                UserId = userId,
                OrderNumber = GenerateOrderNumber(),
                TotalAmount = totalAmount,
                Status = "Pending",
                
                // Billing Information
                BillingFullName = request.BillingFullName,
                BillingAddress = request.BillingAddress,
                BillingAddress2 = request.BillingAddress2,
                BillingCity = request.BillingCity,
                BillingState = request.BillingState,
                BillingZipCode = request.BillingZipCode,
                BillingCountry = request.BillingCountry,
                BillingEmail = request.BillingEmail,
                BillingPhone = request.BillingPhone,
                
                // Shipping Information
                ShippingFullName = request.SameAsBilling ? request.BillingFullName : request.ShippingFullName!,
                ShippingAddress = request.SameAsBilling ? request.BillingAddress : request.ShippingAddress!,
                ShippingAddress2 = request.SameAsBilling ? request.BillingAddress2 : request.ShippingAddress2,
                ShippingCity = request.SameAsBilling ? request.BillingCity : request.ShippingCity!,
                ShippingState = request.SameAsBilling ? request.BillingState : request.ShippingState!,
                ShippingZipCode = request.SameAsBilling ? request.BillingZipCode : request.ShippingZipCode!,
                ShippingCountry = request.SameAsBilling ? request.BillingCountry : request.ShippingCountry!,
                
                // Payment
                PaymentMethod = request.PaymentMethod,
                PaymentCompleted = false,
                
                CreatedAt = DateTime.UtcNow,
                EstimatedDeliveryDate = DateTime.UtcNow.AddDays(7)
            };

            // Add order items
            foreach (var cartItem in cartItems)
            {
                order.OrderItems.Add(new OrderItem
                {
                    ProductId = cartItem.ProductId,
                    ProductName = cartItem.ProductName,
                    UnitPrice = cartItem.Price,
                    Quantity = cartItem.Quantity,
                    ImageUrl = cartItem.ImageUrl
                });
            }

            _context.Orders.Add(order);
            
            // Clear cart after order creation
            _context.CartItems.RemoveRange(cartItems);
            
            await _context.SaveChangesAsync();

            // Return order details
            return await GetOrder(order.Id);
        }
    }
}
