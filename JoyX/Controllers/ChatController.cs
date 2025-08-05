using JoyX.Filters;
using JoyX.Models;
using JoyX.Services;
using Microsoft.AspNetCore.Mvc;

namespace JoyX.Controllers
{

    [TypeFilter(typeof(TokenValidationFilter))]
    public class ChatController : Controller
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly FriendShipService _friendShipService;
        private readonly IUserService _userService;
        private readonly RoomService _roomService;
        private readonly MessageService _messageService;
        private readonly GroupService _groupService;


        public ChatController(FriendShipService friendShipService, IUserService userService, RoomService roomService, IHttpContextAccessor httpContextAccessor, MessageService messageService, GroupService groupService)
        {
            _friendShipService = friendShipService;
            _userService = userService;
            _roomService=roomService;
            _httpContextAccessor=httpContextAccessor;
            _messageService = messageService;
            _groupService=groupService;
        }
        public async Task<IActionResult> Chat(string? idReceiver)
        {
            if (idReceiver != null)
            {
                // lấy ra thông tin user người nhận
                User userSender = await _userService.GetUserByIdAsync(idReceiver!)!;
                Group group = await _groupService.GetGroupById(idReceiver!);
                List<User> friends = await _friendShipService.FriendList();
                if (userSender != null)
                {
                    FriendShip? friend = await _friendShipService.GetFriend(idReceiver);
                    await _roomService.CreateRoom(friend?.Id!, idReceiver);
                    var room = await _roomService.GetRoomById(friend?.Id!);
                    if (room!=null)
                    {
                        // lấy ra roomId lưu trong sesstion
                        _httpContextAccessor.HttpContext?.Session.SetString("RoomId", room?.Id!);
                        //lấy ra danh sách message trong phòng
                        List<Message>? messages = await _messageService.GetListMessageByRoomIdAsync(room?.Id!);
                        if (messages?.Count > 0)
                        {
                            await _messageService.ReadMessageByRoom(messages);
                        }
                        ViewBag.Messages = messages!;
                        //lấy ra danh sách các ngày trong tin nhắn không trùng nhau
                        HashSet<DateTime> arrTimestamps = new HashSet<DateTime>();
                        foreach (var i in messages!)
                        {
                            DateTime timestamp = (DateTime)i.Timestamp!;
                            DateTime dateOnly = timestamp.Date;
                            // Kiểm tra xem dateOnly đã tồn tại trong danh sách chưa
                            arrTimestamps.Add(dateOnly);
                        }
                        ViewBag.Timestamps = arrTimestamps;
                        ViewBag.Friends = friends;
                        UserOrGroupChatViewModel userOrGroup = new UserOrGroupChatViewModel() { Id = userSender?.Id!, RoomId = room?.Id!, Name = userSender?.HoTen, UrlAnhDaiDien= userSender?.UrlAnhDaiDien, User = userSender };
                        return View(userOrGroup);
                    }
                }
                //
                if (group != null)
                {
                    await _roomService.CreateRoomGroup(group?.Id!);
                    var room = await _roomService.GetRoomById(group?.Id!);
                    if (room!=null)
                    {
                        // lấy ra roomId lưu trong sesstion
                        _httpContextAccessor.HttpContext?.Session.SetString("RoomId", room?.Id!);
                        //lấy ra danh sách message trong phòng
                        List<Message>? messages = await _messageService.GetListMessageByRoomIdAsync(room?.Id!);
                        if (messages?.Count > 0)
                        {
                            await _messageService.ReadMessageByRoom(messages);
                        }
                        ViewBag.Messages = messages!;
                        //lấy ra danh sách các ngày trong tin nhắn không trùng nhau
                        HashSet<DateTime> arrTimestamps = new HashSet<DateTime>();
                        foreach (var i in messages!)
                        {
                            DateTime timestamp = (DateTime)i.Timestamp!;
                            DateTime dateOnly = timestamp.Date;
                            // Kiểm tra xem dateOnly đã tồn tại trong danh sách chưa
                            arrTimestamps.Add(dateOnly);
                        }
                        ViewBag.Timestamps = arrTimestamps;
                        ViewBag.Friends = friends;
                        UserOrGroupChatViewModel userOrGroup = new UserOrGroupChatViewModel() { Id = group?.Id!, RoomId = room?.Id!, Name = group?.GroupName, UrlAnhDaiDien= group?.UrlAvatarGroup, Group = group };
                        return View(userOrGroup);
                    }
                }
            }
            return View();
        }
        public async Task<IActionResult> RemoveRoomById(string roomId)
        {
            if (roomId != null)
            {
                await _roomService.RemoveRoomById(roomId)!;
            }
            return RedirectToAction("Chat", "Chat");
        }
        
        public async Task<IActionResult> RemoveConversationHistoryMessage(string roomId)
        {
            var userId = _httpContextAccessor.HttpContext?.Session.GetString("UserId");
            if (roomId != null)
            {
                await _messageService.DeleteAllMessageConversation(userId!, roomId)!;
            }
            return RedirectToAction("Chat", "Chat");
        }
    }
}
