using JoyX.Forms;
using JoyX.Models;
using JoyX.MongoDb;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace JoyX.Services
{
    public class ReelService
    {
        private readonly IMongoCollection<Reels> _reelCollection;
        private readonly IUserService _userService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        public ReelService(IOptions<MongoDBSettings> mongoDbSettings, IHttpContextAccessor httpContextAccessor, IUserService userService)
        {
            var mongoClient = new MongoClient(
                    mongoDbSettings.Value.ConnectionString);

            var mongoDatabase = mongoClient.GetDatabase(
                     mongoDbSettings.Value.DatabaseName);

            _reelCollection = mongoDatabase.GetCollection<Reels>(
                    mongoDbSettings.Value.ReelsCollectionName);
            //
            _httpContextAccessor = httpContextAccessor;
            _userService = userService;
            // Trong nơi khởi tạo MongoDB
            var keys = Builders<Reels>.IndexKeys.Ascending("ExpirationTime");
            var options = new CreateIndexOptions { ExpireAfter = TimeSpan.FromHours(24) };
            var model = new CreateIndexModel<Reels>(keys, options);

            _reelCollection.Indexes.CreateOne(model);   
        }
        public async Task<Reels?> CreateReel(ReelViewModel reelViewModel)
        {
            if(reelViewModel != null)
            {
                Reels reel = new Reels()
                {
                    User = reelViewModel.User,
                    Image = reelViewModel.Image?.FileName,
                    ExpirationTime = DateTime.Now,
                    CreatedAt = DateTime.Now,
                };
                await _reelCollection.InsertOneAsync(reel);
                return reel;
            }
            return null;
        }
        public async Task<Reels?> GetReelsByIdAsync(string reelId)
        {
            var reel = await _reelCollection.Find(r => r.Id == reelId).FirstOrDefaultAsync();
            if(reel != null)
            {
                return reel;
            }
            return null;
        }
        public async Task<List<Reels>?> GetAllReelsByIdAsync(string userId)
        {
            var reels = await _reelCollection.Find(r => r.User!.Id == userId).ToListAsync();
            if (reels.Count > 0)
            {
                return reels;
            }
            return null;
        }
        public async Task<List<Reels>?> GetAllReelsAsync()
        {
            var reels = await _reelCollection.Find(r => true).ToListAsync();
            if (reels.Count > 0)
            {
                return reels;
            }
            return null;
        }
        public async Task<bool> DeleteReelsAsync(string reelId)
        {
            var userId = _httpContextAccessor.HttpContext?.Session.GetString("UserId");
            var deleteResult = await _reelCollection.DeleteOneAsync(r => r.Id == reelId && r.User!.Id == userId);
            if (deleteResult.IsAcknowledged && deleteResult.DeletedCount > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public async Task<bool> AddViewerToReel(string reelId, string viewerId)
        {
            var filter = Builders<Reels>.Filter.Eq(r => r.Id, reelId);
            var update = Builders<Reels>.Update.AddToSet(r => r.ViewerIds, viewerId);

            var updateResult = await _reelCollection.UpdateOneAsync(filter, update);

            return updateResult.IsAcknowledged && updateResult.ModifiedCount > 0;
        }
        public async Task CleanupExpiredReelsAsync()
        {
            var expiredReels = await _reelCollection.Find(r => r.ExpirationTime <= DateTime.Now).ToListAsync();
            foreach (var reel in expiredReels)
            {
                await _reelCollection.DeleteOneAsync(r => r.Id == reel.Id);
            }
        }
    }
}
