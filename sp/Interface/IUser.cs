using sp.Model;

namespace sp.Interface
{
    public interface IUser
    {
        Task<IEnumerable<User>> GetAll();
        Task<int>Add(User user);
        Task<bool>Delete(Guid Id);
        Task<bool> Update(User user);
        Task<User> GetById(Guid Id);
    }
}
