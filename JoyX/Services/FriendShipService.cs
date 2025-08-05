using JoyX.Forms;
using JoyX.Models;
using JoyX.MongoDb;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using MongoDB.Driver;


namespace JoyX.Services
{
    public class FriendShipService
    {
        private readonly IMongoCollection<FriendShip> _friendShipsCollection;
        private readonly IMongoCollection<User> _userCollection;
        private readonly IUserService _userService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        public FriendShipService(IOptions<MongoDBSettings> mongoDbSettings, IUserService userService, IHttpContextAccessor httpContextAccessor)
        {
            var mongoClient = new MongoClient(
                    mongoDbSettings.Value.ConnectionString);

            var mongoDatabase = mongoClient.GetDatabase(
                     mongoDbSettings.Value.DatabaseName);

            _friendShipsCollection = mongoDatabase.GetCollection<FriendShip>(
                    mongoDbSettings.Value.FriendShipsCollectionName);
            _userCollection = mongoDatabase.GetCollection<User>(
                   mongoDbSettings.Value.UsersCollectionName);
            //
            _userService=userService;
            _httpContextAccessor = httpContextAccessor;
        }
        //check quan hệ bạn bè
        public async Task<int> CheckFriendShipExist(string idReceiver)
        {
            var sender = await _userService.GetUserByHttpContextUser();
            var receiver = await _userService.GetUserByIdAsync(idReceiver)!;

            var filter = Builders<FriendShip>.Filter.All(x => x.Users, new List<string> { sender?.Id!, receiver?.Id! });
            // Thực hiện truy vấn để lấy mối quan hệ bạn bè
            var friendRelationship = _friendShipsCollection.Find(filter).FirstOrDefault();
            if (friendRelationship == null)
            {
                //chua ket ban
                return -1;
            }
            if (friendRelationship != null && friendRelationship.IsAccepted == false)
            {
                //lời mời kết bạn không phải mình gửi
                if (friendRelationship.SenderId == sender?.Id)
                {
                    return 1;
                }
                if (friendRelationship.SenderId != sender?.Id)
                {
                    return 2;
                }
            }
            return 0;
        }
        //
        public async Task<FriendShip?> GetFriend(string idReceiver)
        {
            var senderId = _httpContextAccessor.HttpContext?.Session.GetString("UserId");
            var receiver = await _userService.GetUserByIdAsync(idReceiver)!;

            if (senderId != null && receiver != null!)
            {
                var filter = Builders<FriendShip>.Filter.All(x => x.Users, new List<string> { senderId, receiver?.Id! });
                // Thực hiện truy vấn để lấy mối quan hệ bạn bè
                var friendRelationship = _friendShipsCollection.Find(filter).FirstOrDefault();
                if (friendRelationship == null)
                {
                    //chua ket ban
                    return null;
                }
                if (friendRelationship != null! && friendRelationship.IsAccepted == false)
                {
                    //lời mời kết bạn không phải mình gửi
                    if (friendRelationship.SenderId == senderId)
                    {
                        return null;
                    }
                    if (friendRelationship.SenderId != senderId)
                    {
                        return null;
                    }
                }
                return friendRelationship;
            }
            return null;
        }
        // ket ban
        public async Task<FriendShip?> AddFriend(string idReceiver)
        {
            var senderId = _httpContextAccessor.HttpContext?.Session.GetString("UserId");
            User Sender = await _userService.GetUserByIdAsync(senderId!)!;
            User Receiver = await _userService.GetUserByIdAsync(idReceiver)!;

            if (Sender != null && Receiver != null)
            {
                var filter = Builders<FriendShip>.Filter.All(x => x.Users, new List<string> { Sender?.Id!, Receiver?.Id! });
                var friendRelationship = _friendShipsCollection.Find(filter).FirstOrDefault();
                if (friendRelationship == null)
                {
                    FriendShip friendShip = new FriendShip()
                    {
                        SenderId = Sender?.Id,
                        Users = new List<string> { Sender?.Id!, Receiver?.Id! },
                        CreatedAt = DateTime.Now,
                    };
                    await _friendShipsCollection.InsertOneAsync(friendShip);
                    return friendShip;
                }
                return null;
            }
            else
            {
                throw new Exception("Request add user error!");
            }
        }
        //xoa ban
        public async Task RemoveFriend(string idReceiver)
        {
            var Sender = await _userService.GetUserByHttpContextUser();
            var Receiver = await _userService.GetUserByIdAsync(idReceiver)!;

            if (Sender != null && Receiver != null)
            {
                var filter = Builders<FriendShip>.Filter.All(x => x.Users, new List<string> { Sender?.Id!, Receiver?.Id! });
                var friendRelationship = _friendShipsCollection.Find(filter).FirstOrDefault();
                if (friendRelationship != null)
                {
                    await _friendShipsCollection.DeleteOneAsync(f => f.Id == friendRelationship.Id);
                }
            }
            else
            {
                throw new Exception("Request remove user error!");
            }
        }
        public async Task UpdateFriendshipAsync(FriendShip friendship)
        {
            // Thiết lập điều kiện tìm kiếm dựa trên Id của Friendship
            var filter = Builders<FriendShip>.Filter.Eq(f => f.Id, friendship.Id);

            // Thiết lập cập nhật dữ liệu
            var updateDefinition = Builders<FriendShip>.Update.Set(f => f.UpdatedAt, DateTime.UtcNow);

            if (friendship.Users != null)
            {
                updateDefinition = updateDefinition.Set(f => f.Users, friendship.Users);
            }

            if (friendship.Followers != null)
            {
                updateDefinition = updateDefinition.Set(f => f.Followers, friendship.Followers);
            }
            // Thực hiện cập nhật trong cơ sở dữ liệu chỉ khi có giá trị để cập nhật
            if (updateDefinition != null)
            {
                await _friendShipsCollection.UpdateOneAsync(filter, updateDefinition);
            }
        }

        // dong y ket ban
        public async Task AcceptFriend(string idReceiver)
        {
            var sender = await _userService.GetUserByHttpContextUser();
            var receiver = await _userService.GetUserByIdAsync(idReceiver)!;

            if (sender != null! && receiver != null!)
            {
                var filter = Builders<FriendShip>.Filter.All(x => x.Users, new List<string> { sender?.Id!, receiver?.Id! });
                var friendRelationship = _friendShipsCollection.Find(filter).FirstOrDefault();
                if (friendRelationship != null)
                {
                    var update = Builders<FriendShip>.Update.Set(x => x.IsAccepted, true);
                    var result = _friendShipsCollection.UpdateOne(filter, update);
                }
            }
            else
            {
                throw new Exception("Request accept user error!");
            }
        }
        // lay danh sach ban be
        public async Task<List<User>> FriendList()
        {
            //lấy ra id user
            var userId = _httpContextAccessor!.HttpContext!.Session.GetString("UserId")!;
            //lấy ra những document thuộc về idUser
            var filter = Builders<FriendShip>.Filter.All(x => x.Users, new List<string> { userId });
            var friendRelationships = _friendShipsCollection.Find(filter).ToList();
            //khởi tạo 1 list user
            List<User> friendInfoList = new List<User>();

            //duyệt collection friend ship
            foreach (var friendRelationship in friendRelationships)
            {
                //convert id
                if (friendRelationship.IsAccepted)
                {
                    var friendId = friendRelationship?.Users?.Where(id => id != userId).FirstOrDefault();

                    //lọc ra những id thuộc collection user
                    var userFilter = Builders<User>.Filter.Eq(x => x.Id, friendId);

                    //tìm những user thuộc id đó
                    var friendDocument = await _userCollection.Find(userFilter).FirstOrDefaultAsync();

                    if (friendDocument != null)
                    {
                        //thêm user đó vào list user
                        friendInfoList.Add(friendDocument);
                    }
                }
            }
            return friendInfoList;
        }
        //lay danh sach loi moi ket ban và yeu cau ket ban
        public async Task<RequestAndInvitationFriendForm> InvitationAndRequestFriendList(string userId)
        {
            //lấy ra những document thuộc về idUser
            var filter = Builders<FriendShip>.Filter.All(x => x.Users, new List<string> { userId });
            var friendRelationships = _friendShipsCollection.Find(filter).ToList();
            //khởi tạo 1 list user
            List<User>? invitationFriendLists = new List<User>();
            List<User>? requestFriendLists = new List<User>();
            //duyệt collection friend ship
            foreach (var friendRelationship in friendRelationships)
            {
                //convert id
                if (friendRelationship?.IsAccepted == false && friendRelationship?.SenderId != userId)
                {
                    // lấy ra thông tin bạn bè chưa chấp nhận lời mời
                    var friendId = friendRelationship?.Users?.Where(id => id != userId).FirstOrDefault();

                    //lọc ra những id thuộc collection user
                    var userFilter = Builders<User>.Filter.Eq(x => x.Id, friendId);

                    //tìm những user thuộc id đó
                    var friendDocument = await _userCollection.Find(userFilter).FirstOrDefaultAsync();

                    if (friendDocument != null)
                    {
                        //thêm user đó vào list user
                        invitationFriendLists.Add(friendDocument);
                    }
                }
                if (friendRelationship?.IsAccepted == false && friendRelationship?.SenderId == userId)
                {
                    // lấy ra thông tin bạn bè chưa chấp nhận lời mời
                    var friendId = friendRelationship?.Users?.Where(id => id != userId).FirstOrDefault();

                    //lọc ra những id thuộc collection user
                    var userFilter = Builders<User>.Filter.Eq(x => x.Id, friendId);

                    //tìm những user thuộc id đó
                    var friendDocument = await _userCollection.Find(userFilter).FirstOrDefaultAsync();

                    if (friendDocument != null)
                    {
                        //thêm user đó vào list user
                        requestFriendLists.Add(friendDocument);
                    }
                }
            }
            return new RequestAndInvitationFriendForm { InvitationFriends = invitationFriendLists, RequestFriends = requestFriendLists };
        }
        public async Task FollowUserByIdAsync(string senderId, string receiverId)
        {
            // Lấy thông tin người gửi và người nhận
            var sender = await _userService.GetUserByIdAsync(senderId)!;
            var receiver = await _userService.GetUserByIdAsync(receiverId)!;

            // Kiểm tra xem người gửi, người nhận và bạn bè có tồn tại
            if (sender != null && receiver != null)
            {
                // Thêm bạn bè và theo dõi
                var friendship = await AddFriend(receiverId);

                // Kiểm tra xem đã thêm bạn bè thành công không
                if (friendship != null)
                {
                    // Kiểm tra xem người gửi đã làm theo dõi chưa
                    if (!friendship.Followers!.Any(f => f.Id == receiverId))
                    {
                        // Thêm người gửi vào danh sách theo dõi
                        friendship.Followers?.Add(receiver);

                        // Lưu thông tin bạn bè
                        await UpdateFriendshipAsync(friendship);
                    }
                }

            }
        }
        public async Task<List<User>>? FindListFriendByNameAsync(string inputStringNameFriend)
        {
            List<User> friends = await FriendList();
            // Lọc danh sách bạn bè dựa trên tên
            List<User> matchingFriends = friends
       .Where(friend => friend.HoTen != null && friend.HoTen.IndexOf(inputStringNameFriend, StringComparison.OrdinalIgnoreCase) != -1)
       .ToList();

            return matchingFriends;
        }
    }
}
