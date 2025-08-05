using JoyX.Forms;
using JoyX.Models;
using JoyX.MongoDb;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using MongoDB.Driver.Core.Events;

namespace JoyX.Services
{
    public class PostService
    {
        private readonly IMongoCollection<Post> _postCollection;
        private readonly IUserService _userService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly FriendShipService _friendShipService;

        public PostService(IOptions<MongoDBSettings> mongoDbSettings, IHttpContextAccessor httpContextAccessor, IUserService userService, FriendShipService friendShipService)
        {
            var mongoClient = new MongoClient(
                    mongoDbSettings.Value.ConnectionString);

            var mongoDatabase = mongoClient.GetDatabase(
                     mongoDbSettings.Value.DatabaseName);

            _postCollection = mongoDatabase.GetCollection<Post>(
                    mongoDbSettings.Value.PostsCollectionName);
            //
            _httpContextAccessor = httpContextAccessor;
            _userService = userService;
            _friendShipService = friendShipService;
        }
        public async Task CreatePostServiceAsync(PostViewModel postViewModel)
        {
            var userId = _httpContextAccessor.HttpContext?.Session.GetString("UserId");
            List<string> listUrlImgToString = new List<string>();
            if (postViewModel?.UrlImage?.Count > 0)
            {
                foreach (var i in postViewModel.UrlImage!)
                {
                    listUrlImgToString.Add(i.FileName);
                }
            }
            Post post = new Post()
            {
                Id = postViewModel?.Id!,
                AuthorId = userId,
                Title = postViewModel?.Title,
                UrlImage = listUrlImgToString,
                IsPublic = postViewModel?.IsPublic,
                CreatedAt = DateTime.Now
            };
            await _postCollection.InsertOneAsync(post);
        }
        //
        public async Task<bool> UpdatePostServiceByIdAsync(string postId, PostViewModel postViewModel)
        {
            var userId = _httpContextAccessor.HttpContext?.Session.GetString("UserId");

            var filter = Builders<Post>.Filter.Eq(p => p.Id, postId) & Builders<Post>.Filter.Eq(p => p.AuthorId, userId);

            List<string> listUrlImgToString = postViewModel?.UrlImage?.Select(i => i.FileName).ToList() ?? new List<string>();

            var update = Builders<Post>.Update.Set(p => p.UpdatedAt, DateTime.Now);
            if (postViewModel?.UrlImage != null)
            {
                update = update.Set(p => p.UrlImage, listUrlImgToString);
            };
            if (postViewModel?.Title != null)
            {
                update = update.Set(p => p.Title, postViewModel?.Title);
            };
            if (postViewModel?.IsPublic != null)
            {
                update = update.Set(p => p.IsPublic, postViewModel?.IsPublic);
            };
            var updateResult = await _postCollection.UpdateOneAsync(filter, update);

            return updateResult.ModifiedCount > 0;
        }

        //
        public async Task<List<Post>?> GetPostAllByIdUserServiceAsync(string userId)
        {
            var posts = await _postCollection.Find(post => post.AuthorId == userId).ToListAsync();
            if (posts == null)
            {
                return null;
            }
            return posts;
        }
        public async Task<Post?>? GetPostByIdServiceAsync(string postId)
        {
            var posts = await _postCollection.Find(post => post.Id == postId).FirstOrDefaultAsync();
            if (posts == null)
            {
                return null;
            }
            return posts;
        }
        public async Task<List<Post>?> GetPostAllServiceAsync()
        {
            var posts = await _postCollection.Find(p => true).ToListAsync();
            if (posts == null)
            {
                return null;
            }
            return posts;
        }
        public async Task<List<Post>?> GetPostAllByIdAsync(string userId)
        {
            var posts = await _postCollection.Find(p => p.AuthorId == userId).ToListAsync();
            if (posts == null)
            {
                return null;
            }
            return posts;
        }
        //
        public async Task<int?> CreatePostCommentServiceAsync(string postId, Comment comment)
        {
            // Lấy bài đăng hiện tại từ MongoDB
            var post = await _postCollection.Find(p => p.Id == postId).FirstOrDefaultAsync();

            if (post != null)
            {
                // Kiểm tra xem danh sách Comments đã được khởi tạo
                if (post.Comments == null)
                {
                    post.Comments = new List<Comment>();
                }

                var existingComment = post.Comments.FirstOrDefault(c => c.Id == comment.Id);

                if (existingComment != null)
                {
                    // Bình luận đã tồn tại, thực hiện cập nhật hoặc thêm mới
                    existingComment.ReplyComments = comment.ReplyComments;
                    // Cập nhật các thuộc tính khác cần thiết
                }
                else
                {
                    // Nếu bạn muốn thêm một bình luận mới với cùng ID, hãy thêm nó vào danh sách
                    post.Comments.Add(comment);
                }
                // Thêm bình luận vào danh sách Comments


                // Xây dựng một bộ lệnh cập nhật chỉ cập nhật trường Comments
                var update = Builders<Post>.Update.Set(p => p.Comments, post.Comments);

                // Tìm và cập nhật tài liệu bằng bộ lệnh cập nhật
                var filter = Builders<Post>.Filter.Eq(p => p.Id, postId);
                var result = await _postCollection.UpdateOneAsync(filter, update);
                if (result.IsAcknowledged && result.ModifiedCount > 0)
                {
                    return 0;
                }
            }
            return null;
        }
        //Like
        public async Task<int?> AddLikeToPostSeviceAsync(string userId, string postId)
        {
            var filter = Builders<Post>.Filter.Eq(p => p.Id, postId);
            var post = await _postCollection.Find(filter).FirstOrDefaultAsync();
            if (post != null)
            {
                // Lấy danh sách Likes từ tài liệu Post
                List<Like> likes = post.Likes!;
                // Kiểm tra xem có like nào trùng với userId và postId không
                var like = likes.Find(like => like.UserId == userId && like.PostId == postId);

                if (like != null)
                {
                    if (like.IsLike == true)
                    {
                        // Loại bỏ like khỏi danh sách Likes
                        likes.Remove(like);

                        // Cập nhật lại danh sách Likes trong tài liệu Post
                        post.Likes = likes;

                        // Tạo bộ cập nhật để cập nhật danh sách Likes trong tài liệu Post
                        var update = Builders<Post>.Update.Set(x => x.Likes, likes);

                        // Thực hiện cập nhật
                        var updateResult = await _postCollection.UpdateOneAsync(filter, update);
                        if (updateResult.IsAcknowledged && updateResult.ModifiedCount > 0)
                        {
                            return 1;
                        }
                        else
                        {
                            return null;
                        }
                    }
                    //else
                    //{
                    //    // Đặt trường IsLike của like thành false
                    //    like.IsLike = true;

                    //    // Cập nhật lại danh sách Likes trong tài liệu Post
                    //    post.Likes = likes;


                    //    // Tạo bộ cập nhật để cập nhật danh sách Likes trong tài liệu Post
                    //    var update = Builders<Post>.Update.Set(x => x.Likes, likes);

                    //    // Thực hiện cập nhật
                    //    var updateResult = await _postCollection.UpdateOneAsync(filter, update);
                    //}
                }
                else
                {
                    Like newLike = new Like()
                    {
                        UserId= userId,
                        PostId = postId,
                        CreatedAt= DateTime.Now,
                        IsLike=true

                    };
                    // Lấy danh sách Likes từ tài liệu Post
                    likes = post.Likes!;

                    // Thêm like mới vào danh sách Likes
                    likes?.Add(newLike);

                    // Cập nhật lại danh sách Likes trong tài liệu Post
                    post.Likes = likes;

                    // Tạo bộ cập nhật để cập nhật danh sách Likes trong tài liệu Post
                    var update = Builders<Post>.Update.Set(x => x.Likes, likes);

                    // Thực hiện cập nhật
                    var updateResult = await _postCollection.UpdateOneAsync(filter, update);
                    if (updateResult.IsAcknowledged && updateResult.ModifiedCount > 0)
                    {
                        return 0;
                    }
                    else
                    {
                        return null;
                    }
                }
            }
            return 0;
        }
        public async Task<List<Post>>? GetAllPostFriend()
        {
            var friends = await _friendShipService.FriendList();
            var friendIds = friends.Select(friend => friend.Id).ToList();
            var filter = Builders<Post>.Filter.In(p => p.AuthorId, friendIds);
            var posts = await _postCollection.Find(filter).ToListAsync();

            return posts;
        }
        public async Task? AddViewerIdInPost(string viewerId)
        {
            var friendPosts = await GetAllPostFriend()!;

            // Thêm viewerId vào danh sách viewerIds của bài post
            foreach (var post in friendPosts)
            {
                // Kiểm tra null và tạo danh sách mới nếu cần
                post.ViewerIds ??= new List<string>();

                // Kiểm tra xem viewerId đã tồn tại chưa
                if (!post.ViewerIds.Contains(viewerId))
                {
                    // Nếu chưa tồn tại, thêm viewerId vào danh sách
                    post.ViewerIds.Add(viewerId);

                    // Cập nhật lại bài post trong cơ sở dữ liệu
                    var filter = Builders<Post>.Filter.Eq(p => p.Id, post.Id);
                    var update = Builders<Post>.Update.Set(p => p.ViewerIds, post.ViewerIds);

                    await _postCollection.UpdateOneAsync(filter, update);
                }
            }
        }
        public async Task<int?> RemovePostByIdAsync(string postId)
        {
            var filter = Builders<Post>.Filter.Eq(p => p.Id, postId);
            var result = await _postCollection.DeleteOneAsync(filter);
            if (result.DeletedCount == 1)
            {
                return 0;
            }
            else
            {
                return -1;
            }
        }
        public async Task<int?> SetPostModeView(int isPublic, string postId)
        {
            Post? post = await GetPostByIdServiceAsync(postId)!;
            if (post != null)
            {
                // Thiết lập trường isPublic bằng giá trị isMode
                post.IsPublic = isPublic;

                // Lưu trạng thái thay đổi vào cơ sở dữ liệu (ví dụ: sử dụng MongoDB.Driver)
                var filter = Builders<Post>.Filter.Eq(p => p.Id, postId);
                var update = Builders<Post>.Update.Set(p => p.IsPublic, post.IsPublic);

                // Sử dụng MongoClient để cập nhật cơ sở dữ liệu
                var result = await _postCollection.UpdateOneAsync(filter, update);

                // Kiểm tra xem cập nhật có thành công không
                if (result.ModifiedCount > 0)
                {
                    return 0;
                }
            }
            return null;
        }
        //public async Task GetAllUserLikeAllPost()
        //{
        //    var userId = _httpContextAccessor.HttpContext?.Session.GetString("UserId");
        //    var posts = GetPostAllByIdAsync(userId!);

        //}
        public async Task<bool> RemoveCommentOfPostByIdAsync(string userId, string commentId)
        {
            var filter = Builders<Post>.Filter.And(
                Builders<Post>.Filter.ElemMatch(p => p.Comments, c => c.Id == commentId),
                Builders<Post>.Filter.ElemMatch(p => p.Comments, c => c.User!.Id == userId)
            );
            var update = Builders<Post>.Update.PullFilter(p => p.Comments, c => c.Id == commentId);

            var result = await _postCollection.UpdateOneAsync(filter, update);

            return result.ModifiedCount > 0;
        }

        public async Task<bool> RemoveCommentReplyOfPostByIdAsync(string postId, string userId, string commentId, string commentReplyId)
        {
            var post = await GetPostByIdServiceAsync(postId)!;

            if (post != null)
            {
                foreach (var comment in post.Comments!)
                {
                    if (comment.Id == commentId)
                    {
                        var commentReplyToRemove = comment.ReplyComments.FirstOrDefault(cr => cr.Id == commentReplyId && cr.User!.Id == userId);

                        if (commentReplyToRemove != null)
                        {
                            comment.ReplyComments.Remove(commentReplyToRemove);

                            // Cập nhật lại post trong cơ sở dữ liệu
                            var filter = Builders<Post>.Filter.Eq(p => p.Id, postId);
                            var update = Builders<Post>.Update.Set(p => p.Comments, post.Comments);

                            var result = await _postCollection.ReplaceOneAsync(filter, post);

                            return result.ModifiedCount > 0;
                        }
                    }
                }
            }

            return false;
        }


    }
}
