using JoyX.Models;
using JoyX.MongoDb;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace JoyX.Services
{
    public class EmailServices
    {
        private readonly IMongoCollection<User> _usersCollection;
        
        public EmailServices(IOptions<MongoDBSettings> mongoDbSettings)
        {
            var mongoClient = new MongoClient(mongoDbSettings.Value.ConnectionString);
            var mongoDatabase = mongoClient.GetDatabase(mongoDbSettings.Value.DatabaseName);
            _usersCollection = mongoDatabase.GetCollection<User>(
                mongoDbSettings.Value.UsersCollectionName);
        }

        public async Task<bool> CheckEmailExistAsync(string email)
        {
            if(email != null)
            {
                User user = await _usersCollection.Find(u => u.Email == email).FirstOrDefaultAsync();
                if (user != null)
                {
                    return true;
                }
                return false;
            }
            return false;
        }
        public async Task<bool> CheckPhoneExistAsync(string? phone)
        {
            if (phone != null)
            {
                User user = await _usersCollection.Find(u => u.PhoneNumber == phone).FirstOrDefaultAsync();
                if (user != null)
                {
                    return true;
                }
                return false;
            }
            return false;
        }
    }
}
