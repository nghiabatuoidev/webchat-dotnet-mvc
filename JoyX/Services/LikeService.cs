using JoyX.Models;
using JoyX.MongoDb;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace JoyX.Services
{
    public class LikeService
    {
        private readonly IMongoCollection<Like> _likesCollection;
        private readonly PostService _postService;


        public LikeService(IOptions<MongoDBSettings> mongoDbSettings, PostService postService)
        {
            var mongoClient = new MongoClient(
                   mongoDbSettings.Value.ConnectionString);

            var mongoDatabase = mongoClient.GetDatabase(
                     mongoDbSettings.Value.DatabaseName);

            _likesCollection = mongoDatabase.GetCollection<Like>(
                    mongoDbSettings.Value.LikesCollectionName);
            //
            _postService=postService;
        }
        public async Task<Like>? GetLikeByPostId(string userId, string postId)
        {
            var filter = Builders<Like>.Filter.Eq(like => like.PostId, postId) &
                     Builders<Like>.Filter.Eq(like => like.UserId, userId);
            var like = await _likesCollection.Find(filter).FirstOrDefaultAsync();
            return like;
        }
        public async Task<List<Like>>? GetAllLikeByPostId(string userId, string postId)
        {
            var filter = Builders<Like>.Filter.Eq(like => like.PostId, postId) &
                     Builders<Like>.Filter.Eq(like => like.UserId, userId);
            var likes = await _likesCollection.Find(filter).ToListAsync();
            return likes;
        }
        public async Task CreateLikePostSeviceAsync(string userId, string postId)
        {
            //var like = await GetLikeByPostId(userId, postId)!;
            //if (like != null)
            //{
            //    if(like.IsLike == false)
            //    {
            //        var filter = Builders<Like>.Filter.Eq(like => like.PostId, postId) &
            //        Builders<Like>.Filter.Eq(like => like.UserId, userId);
            //        var update = Builders<Like>.Update.Set(like => like.IsLike, true);
            //        _likesCollection.UpdateOne(filter, update);
            //    }else
            //    {
            //        var filter = Builders<Like>.Filter.Eq(like => like.PostId, postId) &
            //        Builders<Like>.Filter.Eq(like => like.UserId, userId);
            //        var update = Builders<Like>.Update.Set(like => like.IsLike, false);
            //        _likesCollection.UpdateOne(filter, update);
            //    }
            //}
            //else
            //{
            //    Like likeNew = new Like()
            //    {
            //        UserId= userId,
            //        PostId = postId,
            //        CreatedAt= DateTime.Now,
            //        IsLike=true

            //    };
            //    await _likesCollection.InsertOneAsync(likeNew);
            //    await _postService.AddLikeToPostSeviceAsync(postId, likeNew?.Id!);
            //}

            // Lấy bài đăng hiện tại từ MongoDB
        }
    }
}
