
using JoyX.Models;
using JoyX.Forms;

namespace JoyX.Services
{
    public interface IAccountService
    {
        public Task<User>? LoginAsync(LoginForm loginForm);
        public Task<bool>? RegisterAsync(RegisterForm registerForm);
        public string HashPassword(string password);
        public bool VerifyPassword(string password, string hashedPassword);

    }
}
