using sp.Model;
using sp.Repositry;

namespace sp.Interface
{
    public class IUserService : IUser
    {
        private readonly IUserRepository _userRepository;

        public IUserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<int> Add(User user)
        {
            return await _userRepository.Add(user);
        }

        public async Task<bool> Delete(Guid Id)
        {
            return await _userRepository.delete(Id);
        }

        public  async Task<IEnumerable<User>> GetAll()
        {
            return await _userRepository.GetAll();
        }

        public async Task<User> GetById(Guid Id)
        {
            return await _userRepository.GetById(Id);
        }

        public async Task<bool> Update(User user)
        {
            return await _userRepository.Update(user);
        }
    }
}
