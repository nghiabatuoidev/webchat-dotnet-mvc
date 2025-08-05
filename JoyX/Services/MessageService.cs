using JoyX.Models;
using JoyX.MongoDb;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace JoyX.Services
{
    public class MessageService
    {
        private readonly IMongoCollection<Message> _messageCollection;
        private readonly FriendShipService _friendShipService;
        private readonly IUserService _userService;
        private readonly IHttpContextAccessor _httpContextAccessor;


        public MessageService(IOptions<MongoDBSettings> mongoDbSettings, FriendShipService friendShipService, IUserService userService, IHttpContextAccessor httpContextAccessor)
        {
            var mongoClient = new MongoClient(
                   mongoDbSettings.Value.ConnectionString);

            var mongoDatabase = mongoClient.GetDatabase(
                     mongoDbSettings.Value.DatabaseName);

            _messageCollection = mongoDatabase.GetCollection<Message>(
                    mongoDbSettings.Value.MessagesCollectionName);
            //
            _friendShipService=friendShipService;
            //
            _userService = userService;
            _httpContextAccessor = httpContextAccessor;

        }
        public async Task<Message?>? CreateMessage(string senderId, string content, string roomId, string? UrlMessageImg)
        {
            if (senderId != null && content != null && roomId !=  null)
            {
                User sender = await _userService.GetUserByIdAsync(senderId)!;
                Message message = new Message()
                {
                    Sender = sender,
                    ConversationId = roomId,
                    Content = content,
                    UrlImgMessage = UrlMessageImg,
                    IsDeleted = false,
                    Timestamp = DateTime.Now
                };
                await _messageCollection.InsertOneAsync(message);
                return message;
            }
            return null;
        }
        public async Task ReadMessageByRoom(List<Message> messageList)
        {
            var filterBuilder = Builders<Message>.Filter;
            var userId = _httpContextAccessor.HttpContext?.Session.GetString("UserId");
            foreach (var message in messageList)
            {
                if (!(message.ViewerIds!.Contains(userId!)) && message.Sender?.Id != userId)
                {
                    message.ViewerIds.Add(userId!);
                    // Cập nhật lại bài message trong cơ sở dữ liệu
                    var filter = Builders<Message>.Filter.Eq(m => m.Id, message.Id);
                    var update = Builders<Message>.Update.Set(m => m.ViewerIds, message.ViewerIds);

                    await _messageCollection.UpdateOneAsync(filter, update);
                }
            }
        }
        public async Task<List<Message>?> GetListMessageByRoomIdAsync(string roomId)
        {
            if (roomId != null)
            {
                var filter = Builders<Message>.Filter.Eq("ConversationId", roomId);
                List<Message> messages = await _messageCollection.Find(filter).ToListAsync();
                return messages;
            }
            return null;
        }
        public async Task<List<Message>?> MessageAll()
        {
            var friendShips = await _friendShipService.FriendList();
            foreach (var friendship in friendShips)
            {
                var filter = Builders<Message>.Filter.All(m => m.ConversationId, friendship.Id);
                List<Message> messageList = await _messageCollection.Find(filter).ToListAsync();
                return messageList;
            }
            return null;
        }
        public async Task<List<Message>?> GetMessageAll(List<Room> rooms)
        {
            var userId = _httpContextAccessor.HttpContext?.Session.GetString("UserId");


            List<Message> allMessages = new List<Message>();
            foreach (var room in rooms)
            {
                var filter = Builders<Message>.Filter.Eq(m => m.ConversationId, room.Id);
                List<Message> messageList = await _messageCollection.Find(filter).ToListAsync();

                allMessages.AddRange(messageList);
            }
            return allMessages;
        }
        //
        public async Task? DeleteAllMessageByRoomId(string roomId)
        {
            if (roomId != null)
            {
                var filter = Builders<Message>.Filter.Eq(m => m.ConversationId, roomId);
                await _messageCollection.DeleteManyAsync(filter);
            }
        }
        // xóa cuộc trò chuyện chỉ người xóa mới mất người còn lại thì khong
        public async Task? DeleteAllMessageConversation(string userId, string roomId)
        {
            if (roomId != null)
            {
                var filter = Builders<Message>.Filter.Eq(m => m.ConversationId, roomId);
                // Thêm userId vào danh sách UserDeleted trong mỗi tin nhắn
                var update = Builders<Message>.Update.PushEach(m => m.UserDeleted, new List<string> { userId });

                // Cập nhật danh sách tin nhắn
                await _messageCollection.UpdateManyAsync(filter, update);
            }
        }
        public async Task<int>? RecallMessageByIdAsync(string messageId, string userId)
        {
            if (messageId != null && userId != null)
            {
                var filter = Builders<Message>.Filter.And(Builders<Message>.Filter.Eq(m => m.Id, messageId), Builders<Message>.Filter.Eq(m => m.Sender!.Id, userId));
                // Update the document to set IsDeleted to true
                var update = Builders<Message>.Update.Set(m => m.IsDeleted, true);

                var result = await _messageCollection.UpdateOneAsync(filter, update);
                if (result.IsAcknowledged && result.ModifiedCount > 0)
                {
                    // Return 0 for success
                    return 0;
                }
            }
            return -1;
        }
        //
        public async Task? DeletedMessageByIdAsync(string messageId, string roomId)
        {
            var userId =  _httpContextAccessor.HttpContext?.Session.GetString("UserId");
            if (messageId != null && roomId != null && userId != null)
            {
                // Create a filter to find the message with the given Id and ConversationId
                var filter = Builders<Message>.Filter.And(
                    Builders<Message>.Filter.Eq(m => m.Id, messageId),
                    Builders<Message>.Filter.Eq(m => m.ConversationId, roomId)
                );

                // Add the userId to the UserDeleted list in each matching message
                var update = Builders<Message>.Update.PushEach(m => m.UserDeleted, new List<string> { userId });

                // Update the messages in the database based on the filter
                await _messageCollection.UpdateManyAsync(filter, update);
            }
        }
    }
}
