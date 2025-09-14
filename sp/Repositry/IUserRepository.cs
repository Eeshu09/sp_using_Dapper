using sp.Model;

namespace sp.Repositry
{
    public interface IUserRepository
    {
        Task<IEnumerable<User>> GetAll();
        Task<int> Add(User user);
        Task<bool> delete(Guid Id);
        Task<bool> Update(User user);
        Task<User> GetById(Guid Id);
    }
}
