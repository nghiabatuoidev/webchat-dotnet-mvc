using JoyX.Forms;
using JoyX.Models;
using JoyX.MongoDb;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace JoyX.Services
{
    public class AccountService : IAccountService
    {
        private readonly IMongoCollection<User> _usersCollection;

        public AccountService(IOptions<MongoDBSettings> mongoDbSettings)
        {
            var mongoClient = new MongoClient(
                    mongoDbSettings.Value.ConnectionString);

            var mongoDatabase = mongoClient.GetDatabase(
                     mongoDbSettings.Value.DatabaseName);

            _usersCollection = mongoDatabase.GetCollection<User>(
                    mongoDbSettings.Value.UsersCollectionName);
        }
        public async Task<User>? LoginAsync(LoginForm loginViewModel)
        {
            User user = await _usersCollection.Find(u => u.PhoneNumber == loginViewModel.PhoneNumber).FirstOrDefaultAsync();
            // Verify password
            if (BCrypt.Net.BCrypt.Verify(loginViewModel.Password, user.Password))
            {
                return user;
            }
            else
            {
                throw new Exception("Sai mật khẩu!");
            }
        }
        public async Task<bool>? RegisterAsync (RegisterForm registerForm)
        {
            if(registerForm != null)
            {
                if(registerForm.Password != registerForm.PasswordAgain)
                {
                    throw new Exception("Mật khẩu không khớp!");
                }
                //hash password
                string hashPassword = HashPassword(registerForm.Password!);

                User user = new User {
                    PhoneNumber = registerForm.PhoneNumber,
                    Password = hashPassword,
                    Role = UserRole.User,
                    CreatedAt = DateTime.Now,
                };
                await _usersCollection.InsertOneAsync(user);
                return true;
            }
            return false;
        }
        public string HashPassword(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password);
        }
        public bool VerifyPassword(string password, string hashedPassword)
        {
            return BCrypt.Net.BCrypt.Verify(password, hashedPassword);
        }

    }
}
