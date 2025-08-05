using JoyX.Forms;
using JoyX.Models;
using JoyX.MongoDb;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using System.Text.RegularExpressions;

namespace JoyX.Services
{
    public class RoomService
    {
        private readonly IMongoCollection<Room> _roomCollection;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly MessageService _messageService;
        private readonly FriendShipService _friendShipService;
        private readonly IUserService _userService;
        private readonly GroupService _groupService;


        public RoomService(IOptions<MongoDBSettings> mongoDbSettings, IHttpContextAccessor httpContextAccessor, IUserService userService, MessageService messageService, FriendShipService friendShipService, GroupService groupService)
        {
            var mongoClient = new MongoClient(
                   mongoDbSettings.Value.ConnectionString);

            var mongoDatabase = mongoClient.GetDatabase(
                     mongoDbSettings.Value.DatabaseName);

            _roomCollection = mongoDatabase.GetCollection<Room>(
                    mongoDbSettings.Value.RoomsCollectionName);
            //
            _httpContextAccessor = httpContextAccessor;

            _userService = userService;
            _messageService = messageService;
            _friendShipService = friendShipService;
            _groupService = groupService;
        }
        public async Task<List<Room>> GetAllRoomExistUser(string userId)
        {
            var filter = Builders<Room>.Filter.Or(
            Builders<Room>.Filter.ElemMatch(r => r.Members, member => member.Id == userId),
            Builders<Room>.Filter.ElemMatch(r => r.MemberGroups, memberGroup => memberGroup.Member!.Id == userId)
            );

            var rooms = await _roomCollection.Find(filter).ToListAsync();

            return rooms;
        }
        public async Task CreateRoom(string friendShipId, string receiverId)
        {
            var userId = _httpContextAccessor.HttpContext?.Session.GetString("UserId")!;
            var user = await _userService.GetUserByIdAsync(userId)!;
            var userReceiver = await _userService.GetUserByIdAsync(receiverId)!;

            if (friendShipId != null)
            {
                var room = await GetRoomById(friendShipId);
                if (room == null)
                {

                    Room roomNew = new Room()
                    {
                        Id = friendShipId,
                        Members = new List<User> { user, userReceiver },
                        CreatedAt = DateTime.Now,
                    };
                    await _roomCollection.InsertOneAsync(roomNew);
                }
                return;
            }
        }
        public async Task<bool> AddMemberToRoomAsync(List<string> memberIds, string groupId)
        {
            List<GroupMemberRelationShip> memberGroupRelationShips = new List<GroupMemberRelationShip>();
            foreach (var memberId in memberIds)
            {
                var member = await _userService.GetUserByIdAsync(memberId)!;
                //tạo ra 1 quan hệ thành viên có trạng thái là accepted
                if (member != null)
                {
                    // Create a member-group relationship with the accepted status
                    GroupMemberRelationShip memberGroupRelationShip = new GroupMemberRelationShip()
                    {
                        Member = member,
                        IsAccepted = true
                    };
                    // Add to the list
                    memberGroupRelationShips.Add(memberGroupRelationShip);
                }
            }
            var filter = Builders<Room>.Filter.Eq(g => g.Id, groupId);
            var update = Builders<Room>.Update.PushEach(g => g.MemberGroups, memberGroupRelationShips);
            var result = await _roomCollection.UpdateOneAsync(filter, update);
            return result.ModifiedCount > 0;
        }
        public async Task CreateRoomGroup(string groupId)
        {
            var userId = _httpContextAccessor.HttpContext?.Session.GetString("UserId")!;
            var group = await _groupService.GetGroupById(groupId);
            if (group != null)
            {
                var room = await GetRoomById(groupId);
                if (room == null)
                {

                    Room roomNew = new Room()
                    {
                        Id = groupId,
                        MemberGroups = group.Members,
                        CreatedAt = DateTime.Now,
                        group = group
                    };
                    await _roomCollection.InsertOneAsync(roomNew);
                }
                return;
            }
        }
        public async Task<Room?> GetRoomById(string roomId)
        {
            var filter = Builders<Room>.Filter.Eq(r => r.Id, roomId);
            var room = await _roomCollection.Find(filter).FirstOrDefaultAsync();
            if (room == null)
            {
                return null;
            }
            return room;
        }
        // xóa room là xóa lịch sử trò chuyện vì mỗi cuộc trò chuyện là 1 room
        public async Task RemoveRoomById(string roomId)
        {
            if (roomId != null)
            {
                var filter = Builders<Room>.Filter.Eq(r => r.Id, roomId);
                await _roomCollection.DeleteOneAsync(filter);
                await _messageService.DeleteAllMessageByRoomId(roomId)!;
            }

        }
        public async Task<List<ConversationInfoViewModel>?> GetRoomAllExistMessage()
        {
            var userId = _httpContextAccessor.HttpContext?.Session.GetString("UserId");
            List<ConversationInfoViewModel> ConversationInfoList = new List<ConversationInfoViewModel>();
            //lấy ra tát cả các room mà user tham gia
            var filterRoom = Builders<Room>.Filter.Or(
            Builders<Room>.Filter.ElemMatch(r => r.Members, h => h.Id == userId),
            Builders<Room>.Filter.ElemMatch(r => r.MemberGroups, g => g.Member!.Id == userId)
            );
            var roomOfUsers = await _roomCollection.Find(filterRoom).ToListAsync();
            if (roomOfUsers == null) return null;
            //duyệt các room đó
            foreach (var room in roomOfUsers)
            {
                //lấy ra message room đó
                List<Message>? message = await _messageService.GetListMessageByRoomIdAsync(room.Id!);
                if (message == null) return null;
                //lấy ra tin nhắn cuối cùng
                Message? newMessage = message?.LastOrDefault();
                if (newMessage != null)
                {
                    if (room?.Members != null)
                    {
                        foreach (var member in room.Members!)
                        {
                            if (member.Id != userId)
                            {
                                ConversationInfoViewModel conversationInfoUser = new ConversationInfoViewModel()
                                {
                                    ConversationId = room.Id,
                                    ReceiverId = member.Id,
                                    UrlAvatar = member?.UrlAnhDaiDien,
                                    Name = member?.HoTen,
                                    NewMessage = newMessage, 
                                    Role = member?.Role
                                };
                                ConversationInfoList.Add(conversationInfoUser);
                            }
                        }
                    }
                    else if (room?.group != null)
                    {
                        ConversationInfoViewModel conversationInfoUser = new ConversationInfoViewModel()
                        {
                            ConversationId = room.Id,
                            ReceiverId = room.group.Id,
                            UrlAvatar = room?.group.UrlAvatarGroup,
                            Name = room?.group.GroupName,
                            NewMessage = newMessage,
                            Type = "Group"
                        };
                        ConversationInfoList.Add(conversationInfoUser);
                    }
                }
            }
            return ConversationInfoList;
        }
        public async Task LeftRoomService(string groupId)
        {
            // lấy ra group cần xóa
            User user = await _userService.GetUserByHttpContextUser();
            var memberId = user.Id;
            //lọc group
            var filter = Builders<Room>.Filter.And(
            Builders<Room>.Filter.Eq(g => g.Id, groupId),
            Builders<Room>.Filter.ElemMatch(g => g.MemberGroups, m => m.Member!.Id == memberId)
            );
            var update = Builders<Room>.Update.PullFilter(g => g.MemberGroups, m => m.Member!.Id == memberId);
            var result = await _roomCollection.UpdateOneAsync(filter, update); // cập nhật nhóm
        }
    }
}
