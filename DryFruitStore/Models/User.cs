using System.ComponentModel.DataAnnotations;

namespace DryFruitStore.Models
{
    public class User
    {
        [Key] // Marks this property as Primary Key
        public int Id { get; set; }

        [Required] // Cannot be NULL
        public string FullName { get; set; }

        [Required]
        [EmailAddress] // Validates email format
        public string Email { get; set; }

        [Required]
        public string PasswordHash { get; set; }
        public string Role { get; set; } // 👈 NEW

    }
}
