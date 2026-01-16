using DryFruitStore.Models;
using DryFruitStore.Repositories.Interface;
using DryFruitStore.Services.Interface;
using System.Security.Cryptography;
using System.Text;

namespace DryFruitStore.Services.Implementations
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepo;

        public AuthService(IUserRepository userRepo)
        {
            _userRepo = userRepo;
        }

        public bool Register(User user, string password)
        {
            if (_userRepo.GetByEmail(user.Email) != null)
                return false; // Email already exists

            user.PasswordHash = HashPassword(password);
            _userRepo.Add(user);
            _userRepo.Save();
            return true;
        }

        public User Login(string email, string password)
        {
            var user = _userRepo.GetByEmail(email);
            if (user == null)
                return null;

            return user.PasswordHash == HashPassword(password) ? user : null;
        }

        private string HashPassword(string password)
        {
            using var sha = SHA256.Create();
            var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(bytes);
        }
    }
}
