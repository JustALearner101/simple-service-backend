
using Ngulik.Repository;

namespace Ngulik.Service.Impl
{
    public class UserServiceImpl : UserServiceInterface
    {

        private readonly UserRepoInterface _userRepository;
        public UserServiceImpl(UserRepoInterface userRepository)
        {
            _userRepository = userRepository;
        }
        public Task<string> GetData(UserDTO user)
        {
            var result = _userRepository.GetData(user);

            return result;
        }

        public Task<string> Login(string username, string password)
        {
            var result = _userRepository.Login(username, password);
            return result;
        }

        public Task<string> Register(string username, string password, string email)
        {
            var result = _userRepository.Register(username, password, email);
            return result;
        }
    }
}
