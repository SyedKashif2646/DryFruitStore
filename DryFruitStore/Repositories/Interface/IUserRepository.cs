using DryFruitStore.Models;

namespace DryFruitStore.Repositories.Interface
{
    public interface IUserRepository
    {
        User GetByEmail(string email);
        void Add(User user);
        void Save();
    }
}
