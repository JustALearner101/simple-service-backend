namespace Ngulik.Repository
{
    public interface UserRepoInterface
    {
        Task<string> Login(string username, string password);
        Task<string> Register(string username, string password, string email);
        Task<string> GetData(UserDTO user);
    }
}
