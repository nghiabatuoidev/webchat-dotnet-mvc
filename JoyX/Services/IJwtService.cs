using JoyX.Models;

namespace JoyX.Services
{
    public interface IJwtService
    {
        public string GenerateAccesstoken(User user);
        public string GenerateRefreshToken(User user);

        public bool VerifyToken(string token);
    }
}
