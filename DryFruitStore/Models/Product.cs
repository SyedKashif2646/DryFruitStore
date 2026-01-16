using System.ComponentModel.DataAnnotations;

namespace DryFruitStore.Models
{
    public class Product
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        public string Description { get; set; }

        [Required]
        public decimal Price { get; set; }

        [Required]
        public int Quantity { get; set; }

        public string ImagePath { get; set; } // 👈 only path saved
    }
}
