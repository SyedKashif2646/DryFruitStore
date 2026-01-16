using DryFruitStore.Models;

namespace DryFruitStore.Services.Interface
{
    public interface IAuthService
    {
        bool Register(User user, string password);
        User Login(string email, string password);
    }
}
