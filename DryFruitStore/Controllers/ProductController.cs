using DryFruitStore.Data;
using DryFruitStore.Models;
using DryFruitStore.Models.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DryFruitStore.Controllers
{
    [ApiController]
    [Route("api/products")]
    public class ProductController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;

        public ProductController(
            ApplicationDbContext context,
            IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        // 👑 ONLY ADMIN CAN ADD PRODUCT
        [Authorize(Roles = "Admin")]
        [HttpPost("add")]
        public IActionResult AddProduct([FromForm] ProductCreateDto model)
        {
            // 1️⃣ Get image folder path from appsettings
            var folderPath = _configuration["ProductImageSettings:ImageFolderPath"];

            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            // 2️⃣ Create unique file name
            var fileName = Guid.NewGuid() + Path.GetExtension(model.Image.FileName);
            var fullPath = Path.Combine(folderPath, fileName);

            // 3️⃣ Save image to laptop
            using (var stream = new FileStream(fullPath, FileMode.Create))
            {
                model.Image.CopyTo(stream);
            }

            // 4️⃣ Save product info in DB (ONLY path)
            var product = new Product
            {
                Name = model.Name,
                Description = model.Description,
                Price = model.Price,
                Quantity = model.Quantity,
                ImagePath = fullPath // 👈 store path only
            };

            _context.Products.Add(product);
            _context.SaveChanges();

            return Ok(new
            {
                message = "Product added successfully",
                product.Id
            });
        }

        // 👑 ADMIN ONLY - UPDATE PRODUCT
        [Authorize(Roles = "Admin")]
        [HttpPut("update/{id}")]
        public IActionResult UpdateProduct(int id, [FromForm] ProductUpdateDto model)
        {
            try
            {
                var product = _context.Products.Find(id);
                if (product == null)
                    return NotFound(new { message = "Product not found" });

                // Update basic info
                product.Name = model.Name;
                product.Description = model.Description;
                product.Price = model.Price;
                product.Quantity = model.Quantity;

                // Update image if new one is provided
                if (model.Image != null)
                {
                    // Delete old image
                    if (System.IO.File.Exists(product.ImagePath))
                    {
                        System.IO.File.Delete(product.ImagePath);
                    }

                    // Save new image
                    var folderPath = _configuration["ProductImageSettings:ImageFolderPath"];
                    if (!Directory.Exists(folderPath))
                        Directory.CreateDirectory(folderPath);

                    var fileName = Guid.NewGuid() + Path.GetExtension(model.Image.FileName);
                    var fullPath = Path.Combine(folderPath, fileName);

                    using (var stream = new FileStream(fullPath, FileMode.Create))
                    {
                        model.Image.CopyTo(stream);
                    }

                    product.ImagePath = fullPath;
                }

                _context.Products.Update(product);
                _context.SaveChanges();

                return Ok(new
                {
                    message = "Product updated successfully",
                    product.Id
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error updating product", error = ex.Message });
            }
        }

        // 👑 ADMIN ONLY - DELETE PRODUCT
        [Authorize(Roles = "Admin")]
        [HttpDelete("delete/{id}")]
        public IActionResult DeleteProduct(int id)
        {
            try
            {
                var product = _context.Products.Find(id);
                if (product == null)
                    return NotFound(new { message = "Product not found" });

                // Delete image file
                if (System.IO.File.Exists(product.ImagePath))
                {
                    System.IO.File.Delete(product.ImagePath);
                }

                _context.Products.Remove(product);
                _context.SaveChanges();

                return Ok(new { message = "Product deleted successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error deleting product", error = ex.Message });
            }
        }

        // 👑 ADMIN ONLY - GET PRODUCT BY ID (for edit)
        [Authorize(Roles = "Admin")]
        [HttpGet("{id}")]
        public IActionResult GetProductById(int id)
        {
            try
            {
                var product = _context.Products.Find(id);
                if (product == null)
                    return NotFound(new { message = "Product not found" });

                return Ok(product);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error fetching product", error = ex.Message });
            }
        }

        // PUBLIC - GET ALL PRODUCTS
        [HttpGet]
        public IActionResult GetAllProducts()
        {
            try
            {
                var products = _context.Products.ToList();
                return Ok(products);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error fetching products", error = ex.Message });
            }
        }
    }

}