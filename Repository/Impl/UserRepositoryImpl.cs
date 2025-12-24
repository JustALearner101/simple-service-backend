
using Microsoft.EntityFrameworkCore;
using Ngulik.Data;
using Ngulik.Model;
using BCrypt.Net;

namespace Ngulik.Repository.Impl
{
    public class UserRepositoryImpl : UserRepoInterface
    {
        private readonly ApplicationDbContext _context;
        public UserRepositoryImpl(ApplicationDbContext context)
        {
            _context = context;
        }
        public Task<string> GetData(UserDTO user)
        {
            var query = _context.Users1.AsQueryable();

            return Task.FromResult("data");

        }

        public async Task<string> Login(string username, string password)
        {

            //Cek user berdasarkan email yang dikirim
            var user1s = _context.Users1.FirstOrDefaultAsync(u => u.Name == username);

            //Jika user tidak ditemukan, balas dalam bentuk json
            if (user1s.Result == null)
            {
                var errorResult = new
                {
                    status = "Error",
                    message = "User not Found",
                    success = false
                };
                return System.Text.Json.JsonSerializer.Serialize(errorResult);
            }

            //Password yang di input harus di hash dulu sebelum di compare
            bool isPasswordValid = BCrypt.Net.BCrypt.Verify(password, user1s.Result.Password);

            if (!isPasswordValid)
            {
                var errorResult = new
                {
                    status = "error",
                    message = "Invalid Password",
                    success = false
                };
                return System.Text.Json.JsonSerializer.Serialize(errorResult);
            }

            var successResult = new
            {
                status = "success",
                message = "Login Successful",
                success = true,
                user = new
                {
                    id = user1s.Result.Id,
                    name = user1s.Result.Name,
                    email = user1s.Result.Email
                }

            };
            return System.Text.Json.JsonSerializer.Serialize(successResult);

        }

        public async Task<string> Register(string username, string password, string email)
        {
            //Cek user berdasarkan email yang dikirim
            var existingUser = _context.Users1.FirstOrDefaultAsync(u => u.Email == email);
            //Jika user sudah ada
            if (existingUser.Result != null)
            {
                var errorResult = new
                {
                    status = "error",
                    message = "Invalid Password",
                    success = false
                };
                return System.Text.Json.JsonSerializer.Serialize(errorResult);
            }
            //Hash password sebelum disimpan
            string hashedPassword = BCrypt.Net.BCrypt.HashPassword(password);
            //Buat user baru
            var newUser = new User1
            {
                Name = username,
                Password = hashedPassword,
                Email = email,
                CreatedAt = DateTime.UtcNow
            };
            //Simpan user ke database
            _context.Users1.Add(newUser);
            _context.SaveChanges();

            var successResult = new {
                status = "Success",
                message = "Successfully Register",
                success = true
            };
            return System.Text.Json.JsonSerializer.Serialize(successResult);
        }
    }
}
