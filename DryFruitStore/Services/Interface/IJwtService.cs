using DryFruitStore.Models;

namespace DryFruitStore.Services.Interface
{
    public interface IJwtService
    {
        string GenerateToken(User user);
    }
}
