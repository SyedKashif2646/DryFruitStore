using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace DryFruitStore.Models
{
    public class ProductCreateDto
    {
        [Required]
        public string Name { get; set; }

        public string Description { get; set; }

        [Required]
        public decimal Price { get; set; }

        [Required]
        public int Quantity { get; set; }

        [Required]
        public IFormFile Image { get; set; } // 👈 image upload
    }
}
