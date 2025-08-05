
using JoyX.Forms;
using JoyX.Models;
using JoyX.MongoDb;
using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;


namespace JoyX.Services
{
    public class CommentService
    {
        private readonly IMongoCollection<Comment> _commentsCollection;
        private readonly FriendShipService _friendShipService;
        private readonly IUserService _userService;
        private readonly PostService _postService;



        public CommentService(IOptions<MongoDBSettings> mongoDbSettings, FriendShipService friendShipService, IUserService userService, PostService postService)
        {
            var mongoClient = new MongoClient(
                   mongoDbSettings.Value.ConnectionString);

            var mongoDatabase = mongoClient.GetDatabase(
                     mongoDbSettings.Value.DatabaseName);

            _commentsCollection = mongoDatabase.GetCollection<Comment>(
                    mongoDbSettings.Value.CommentsCollectionName);
            //
            _friendShipService=friendShipService;
            _userService=userService;
            _postService=postService;
        }
        //
        public async Task<Comment?>? CreateComment(string senderId, string content)
        {
            User? user = await _userService.GetUserByIdAsync(senderId)!;
            Comment comment = new Comment()
            {
                User = user,
                Content = content,
                CreatedAt = DateTime.Now
            };
            await _commentsCollection.InsertOneAsync(comment);
            if (comment != null)
            {
                return comment;
            }
            return null;
        }
        public async Task<bool> RemoveCommentByIdAsync(string userId, string commentId)
        {
            var filter = Builders<Comment>.Filter.And(
        Builders<Comment>.Filter.Eq(c => c!.Id, commentId),
        Builders<Comment>.Filter.Eq(c => c.User!.Id, userId)
        );
            var result = await _commentsCollection.DeleteOneAsync(filter);
            return result.DeletedCount>0;
        }
        public async Task<bool> RemoveCommentReplyByIdAsync(string userId, string commentId, string commentReplyId)
        {
            var filter = Builders<Comment>.Filter.And(
            Builders<Comment>.Filter.Eq(c => c!.Id, commentId),
            Builders<Comment>.Filter.ElemMatch(c => c.ReplyComments, r => r.Id == commentReplyId)
        );
            var update = Builders<Comment>.Update.PullFilter(c => c.ReplyComments, r => r.Id == commentReplyId);

            var result = await _commentsCollection.UpdateOneAsync(filter, update);
            return result.ModifiedCount > 0;
        }
        public async Task<ReplyComment?>? CreateCommentReply(User user, string content, string? commentReplyId, string? commentId1)
        {
            ReplyComment replyComment = new ReplyComment() { };
            if (commentReplyId != null)
            {
                var filterComment2 = Builders<Comment>.Filter.Eq(c => c.Id, commentId1);

                var comment2 = await _commentsCollection.Find(filterComment2).FirstOrDefaultAsync();

                foreach (var c in comment2.ReplyComments)
                {
                    if (c.Id == commentReplyId)
                    {
                        replyComment = new ReplyComment()
                        {
                            Id = ObjectId.GenerateNewId().ToString(),
                            Comment = c,
                            User = user,
                            Content = content,
                            CreatedAt = DateTime.Now,
                        };
                    }
                }
            }
            else
            {
                var filterComment1 = Builders<Comment>.Filter.Eq(c => c.Id, commentId1);
                var comment1 = await _commentsCollection.Find(filterComment1).FirstOrDefaultAsync();
                ReplyComment replyCommentNew = new ReplyComment()
                {
                    Id = comment1.Id,
                    User = comment1.User,
                    Content = comment1.Content,
                    CreatedAt = comment1.CreatedAt,
                    DeletedAt = comment1.DeletedAt,
                };
                replyComment = new ReplyComment()
                {
                    Id = ObjectId.GenerateNewId().ToString(),
                    Comment = replyCommentNew,
                    User = user,
                    Content = content,
                    CreatedAt = DateTime.Now,
                };
                return replyComment;
            }
            return replyComment;
        }
        public async Task<Comment?> GetCommentByIdAsync(string commentId)
        {
            var filter = Builders<Comment>.Filter.Eq(c => c.Id, commentId);
            var comment = await _commentsCollection.Find(filter).FirstOrDefaultAsync();

            return comment;
        }

        public async Task<ReplyComment?>? ReplyComment(string senderId, string postId, string commentId, string content, string? commentReplyId)
        {
            User? user = await _userService.GetUserByIdAsync(senderId)!;
            if (user == null)
            {
                // Xử lý lỗi khi không tìm thấy người dùng
                return null;
            }

            var filterComment1 = Builders<Comment>.Filter.Eq(c => c.Id, commentId);
            Comment comment1 = await _commentsCollection.Find(filterComment1).FirstOrDefaultAsync();

            if (comment1 != null)
            {
                ReplyComment? commentReply = await CreateCommentReply(user, content, commentReplyId, commentId)!;

                if (comment1.ReplyComments == null)
                {
                    comment1.ReplyComments = new List<ReplyComment>();
                }

                if (commentReply != null)
                {
                    comment1.ReplyComments.Add(commentReply!);

                    // Lưu bình luận cập nhật với bình luận con đã thêm
                    var update = Builders<Comment>.Update.Set(c => c.ReplyComments, comment1.ReplyComments);
                    var filter = Builders<Comment>.Filter.Eq(c => c.Id, comment1.Id);
                    await _commentsCollection.UpdateOneAsync(filter, update);

                    // Sau đó, gọi phương thức để cập nhật bình luận trong tài liệu Post
                    var result = await _postService.CreatePostCommentServiceAsync(postId, comment1);

                    return commentReply;
                }
            }

            // Xử lý lỗi khi không tìm thấy bình luận
            return null;
        }

    }
}