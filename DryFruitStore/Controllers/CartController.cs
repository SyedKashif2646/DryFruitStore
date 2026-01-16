using DryFruitStore.Data;
using DryFruitStore.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace DryFruitStore.Controllers
{
    [ApiController]
    [Route("api/cart")]
    [Authorize]
    public class CartController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CartController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ✅ ADD TO CART
        [HttpPost("add")]
        public async Task<IActionResult> AddToCart([FromBody] AddToCartDto model)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            // Check if product exists and has sufficient stock
            var product = await _context.Products.FindAsync(model.ProductId);
            if (product == null)
                return NotFound(new { message = "Product not found" });

            if (product.Quantity < model.Quantity)
                return BadRequest(new { message = "Insufficient stock available" });

            // Check if item already in cart
            var existingCartItem = await _context.CartItems
                .FirstOrDefaultAsync(c => c.UserId == userId && c.ProductId == model.ProductId);

            if (existingCartItem != null)
            {
                // Update quantity
                existingCartItem.Quantity += model.Quantity;
            }
            else
            {
                // Add new item
                var cartItem = new CartItem
                {
                    UserId = userId,
                    ProductId = model.ProductId,
                    Quantity = model.Quantity,
                    AddedAt = DateTime.UtcNow
                };
                _context.CartItems.Add(cartItem);
            }

            await _context.SaveChangesAsync();
            return Ok(new { message = "Added to cart successfully" });
        }

        // ✅ GET CART ITEMS
        [HttpGet]
        public async Task<IActionResult> GetCartItems()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            var cartItems = await _context.CartItems
                .Where(c => c.UserId == userId)
                .Include(c => c.Product)
                .Select(c => new CartItemDto
                {
                    Id = c.Id,
                    ProductId = c.ProductId,
                    ProductName = c.Product.Name,
                    ProductPrice = c.Product.Price,
                    Quantity = c.Quantity,
                    TotalPrice = c.Product.Price * c.Quantity,
                    ImagePath = c.Product.ImagePath
                })
                .ToListAsync();

            // Calculate totals
            var cartSummary = new
            {
                Items = cartItems,
                TotalItems = cartItems.Sum(c => c.Quantity),
                TotalAmount = cartItems.Sum(c => c.TotalPrice)
            };

            return Ok(cartSummary);
        }

        // ✅ UPDATE CART ITEM QUANTITY
        [HttpPut("update/{id}")]
        public async Task<IActionResult> UpdateCartItem(int id, [FromBody] UpdateCartDto model)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            var cartItem = await _context.CartItems
                .FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);

            if (cartItem == null)
                return NotFound(new { message = "Cart item not found" });

            // Check product stock
            var product = await _context.Products.FindAsync(cartItem.ProductId);
            if (product.Quantity < model.Quantity)
                return BadRequest(new { message = "Insufficient stock available" });

            cartItem.Quantity = model.Quantity;
            await _context.SaveChangesAsync();

            return Ok(new { message = "Cart updated successfully" });
        }

        // ✅ REMOVE FROM CART
        [HttpDelete("remove/{id}")]
        public async Task<IActionResult> RemoveFromCart(int id)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            var cartItem = await _context.CartItems
                .FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);

            if (cartItem == null)
                return NotFound(new { message = "Cart item not found" });

            _context.CartItems.Remove(cartItem);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Removed from cart successfully" });
        }

        // ✅ CLEAR CART
        [HttpDelete("clear")]
        public async Task<IActionResult> ClearCart()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            var cartItems = await _context.CartItems
                .Where(c => c.UserId == userId)
                .ToListAsync();

            _context.CartItems.RemoveRange(cartItems);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Cart cleared successfully" });
        }
    }

    // DTOs
    public class AddToCartDto
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; } = 1;
    }

    public class UpdateCartDto
    {
        public int Quantity { get; set; }
    }

    public class CartItemDto
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public decimal ProductPrice { get; set; }
        public int Quantity { get; set; }
        public decimal TotalPrice { get; set; }
        public string ImagePath { get; set; } = string.Empty;
    }
}