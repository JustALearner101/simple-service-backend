public interface UserServiceInterface
{
    public Task<string> Login(string username, string password);
    public Task<string> Register(string username, string password, string email);
    public Task<string> GetData(UserDTO user);
}
