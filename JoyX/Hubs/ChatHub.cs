
using JoyX.Helpers;
using JoyX.Models;
using JoyX.Services;
using Microsoft.AspNetCore.SignalR;



namespace JoyX.Hubs
{
    public class ChatHub : Hub
    {
        private readonly IUserService _userService;
        private readonly FriendShipService _friendShipService;
        private readonly RoomService _roomService;
        private readonly MessageService _messageService;
        private readonly PostService _postService;
        private readonly LikeService _likeService;
        private readonly GroupService _groupService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly CommentService _commentService;
        private readonly FileUploadToFolderHelper _fileUploadToFolderHelper;
        private readonly ReelService _reelService;
        public ChatHub(IUserService userService, IHttpContextAccessor httpContextAccessor,
            FriendShipService friendShipService, RoomService roomService, MessageService messageService
            , PostService postService, LikeService likeService, GroupService groupService, CommentService commentService, FileUploadToFolderHelper fileUploadToFolderHelper, ReelService reelService)
        {
            _userService = userService;
            _httpContextAccessor=httpContextAccessor;
            _friendShipService  = friendShipService;
            _roomService = roomService;
            _messageService = messageService;
            _postService = postService;
            _likeService = likeService;
            _groupService=groupService;
            _commentService=commentService;
            _fileUploadToFolderHelper= fileUploadToFolderHelper;
            _reelService = reelService;
        }
        //khi kết nối signalr
        public override async Task OnConnectedAsync()
        {
            var userId = _httpContextAccessor.HttpContext?.Session.GetString("UserId");
            //update connectid user
            var connectionId = Context.ConnectionId;
            await _userService.UpdateUserConnectId(connectionId);
            //khi click vào bạn bè thì tạo room và lưu roomid vào sesstion
            var roomId = _httpContextAccessor.HttpContext?.Session.GetString("RoomId");
            if (roomId != null)
            {
                //add user vào room
                await Groups.AddToGroupAsync(Context.ConnectionId, roomId!);
            }
            await Clients.All.SendAsync("ReceiverUserOnline", userId);
            //
            await base.OnConnectedAsync();
        }
        //
        public async Task SendRequestAddFriend(string receiverId)
        { 
            var userId = _httpContextAccessor.HttpContext?.Session.GetString("UserId");
            if (receiverId != null && userId != null)
            {
                await _friendShipService.AddFriend(receiverId);
                var friend = await _userService.GetUserByIdAsync(receiverId)!;
                var user = await _userService.GetUserByIdAsync(userId)!;
                var invitationAndRequest = await _friendShipService.InvitationAndRequestFriendList(friend?.Id!);
                await Clients.Client(friend?.ConnectId!).SendAsync("ReceiveAddFriendNotifyUser", invitationAndRequest.InvitationFriends,receiverId, user);
                await Clients.Client(user?.ConnectId!).SendAsync("ReceiveAddFriend",invitationAndRequest.InvitationFriends, receiverId, user);
            }
        }
        // gửi tin nhắn đến bạn bè
        public async Task SendMessageToFriend(string receiverId, string message, string? MessageImgFileName = null)
        {
            var roomId = _httpContextAccessor.HttpContext?.Session.GetString("RoomId")!;
            var userId = _httpContextAccessor.HttpContext?.Session.GetString("UserId")!;
            User receiver = await _userService.GetUserByIdAsync(receiverId)!;
            User user = await _userService.GetUserByIdAsync(userId!)!;

            if (roomId != null && user != null && message != null && receiver != null)
            {
                Message? messageCreated = await _messageService.CreateMessage(userId, message, roomId, MessageImgFileName)!;
                //Đếm tin nhắn chưa đọc và gửi đến người nhận để hiển thị tin nhắn chưa đọc
                var countMessageNoRead = 0;
                var rooms = await _roomService.GetAllRoomExistUser(receiverId!);
                var messages = await _messageService.GetMessageAll(rooms);
                if (messages != null)
                {
                    foreach (var mess in messages)
                    {
                        // Kiểm tra xem ViewerIds không chứa userId và Sender.Id không phải là userId
                        if (!mess.ViewerIds!.Contains(receiverId!) && mess.Sender!.Id != receiverId)
                        {
                            countMessageNoRead++;
                        }
                    }
                }

                await Clients.Group(roomId).SendAsync("SendMessageToFriend", user, receiver, message, roomId, MessageImgFileName, messageCreated);
                await Clients.Clients(receiver?.ConnectId!).SendAsync("ReceiverMessageList", user, receiver, message, roomId, countMessageNoRead);
            }
        }
        public async Task SendMessageToGroup(string receiverId, string message, string? MessageImgFileName = null)
        {
            var roomId = _httpContextAccessor.HttpContext?.Session.GetString("RoomId")!;
            var userId = _httpContextAccessor.HttpContext?.Session.GetString("UserId")!;
            Group group = await _groupService.GetGroupById(roomId);
            Room? room = await _roomService.GetRoomById(roomId);
            User user = await _userService.GetUserByIdAsync(userId)!;
            if (roomId != null && message != null && group != null)
            {
                //lưu tin nhắn vào database
                Message? messageCreated = await _messageService.CreateMessage(userId, message, roomId, MessageImgFileName)!;
                //
                foreach (var members in room?.MemberGroups!)
                {
                    if (members.Member?.Id != userId)
                    {
                        var rooms = await _roomService.GetAllRoomExistUser(members.Member?.Id!);
                        var messages = await _messageService.GetMessageAll(rooms);
                        var countMessageNoRead = 0;
                        if (messages != null)
                        {
                            foreach (var mess in messages)
                            {
                                // Kiểm tra xem ViewerIds không chứa userId và Sender.Id không phải là userId
                                if (!mess.ViewerIds!.Contains(members.Member?.Id!) && mess.Sender!.Id != members.Member?.Id)
                                {
                                    countMessageNoRead++;
                                }
                            }
                        }
                        User member = await _userService.GetUserByIdAsync(members?.Member?.Id!)!;
                        await Clients.Client(member?.ConnectId!).SendAsync("ReceiverMessageListGroup", group, message, roomId, countMessageNoRead);
                    }
                }
                await Clients.Group(roomId).SendAsync("SendMessageToGroup", user, message, roomId, MessageImgFileName, messageCreated);
            }
        }
     
        public async Task CreatePostComment(string postId, string message)
        {
            var userId = _httpContextAccessor.HttpContext?.Session.GetString("UserId")!;
            User user = await _userService.GetUserByIdAsync(userId!)!;
            if (userId != null && user != null && message != "")
            {
                var comment = await _commentService.CreateComment(userId, message)!;
                var result = await _postService.CreatePostCommentServiceAsync(postId, comment!);
                // lấy ra số lượng commnet post để cập nhật html
                Post? post = await _postService.GetPostByIdServiceAsync(postId)!;
                var author = await _userService.GetUserByIdAsync(post?.AuthorId!)!;
                if(author != null)
                {
                    await Clients.Client(author?.ConnectId!).SendAsync("ReceiveCommentPostNotifyUser", user, author?.Id);
                }
                if (post != null)
                {
                    await Clients.All.SendAsync("ReceivePostComment", user, message, result, post, comment);
                }
            }
        }
        public async Task CreatePostCommentReply(string postId, string commentId, string? commentReplyId, string message)
        {
            var userId = _httpContextAccessor.HttpContext?.Session.GetString("UserId")!;
            User user = await _userService.GetUserByIdAsync(userId!)!;
            var comment = await _commentService.GetCommentByIdAsync(commentId)!;
            var comment2 = comment?.ReplyComments.Where(c => c.Id == commentReplyId).FirstOrDefault();
            if (userId != null && user != null && message.Length > 0 && commentId != null && postId != null && comment != null)
            {
                var result = await _commentService.ReplyComment(userId, postId, commentId, message, commentReplyId)!;
                // lấy ra số lượng commnet post để cập nhật html
                Post? post = await _postService.GetPostByIdServiceAsync(postId)!;
                if (post != null)
                {
                    await Clients.All.SendAsync("ReceivePostCommentReply", user, message, result, post, comment, comment2, commentReplyId);
                }

            }
        }
        public async Task SendRemoveCommentById(string commentId)
        {
            var userId = _httpContextAccessor.HttpContext?.Session.GetString("UserId")!;
            var result1 = await _commentService.RemoveCommentByIdAsync(userId, commentId);
            var result2 = await _postService.RemoveCommentOfPostByIdAsync(userId,commentId);
            if(result1 && result2)
            {
                await Clients.All.SendAsync("ReceiveRemoveCommentById", result1, commentId);
            }
        }
        
        //
        public async Task SendRemoveCommentReplyById(string postId, string commentId, string commentReplyId)
        {
            var userId = _httpContextAccessor.HttpContext?.Session.GetString("UserId")!;
            var result2 = await _postService.RemoveCommentReplyOfPostByIdAsync(postId, userId, commentId, commentReplyId);
            var result1= await _commentService.RemoveCommentReplyByIdAsync(userId, commentId, commentReplyId);
            await Clients.All.SendAsync("ReceiveRemoveCommentReplyById", commentReplyId);
        }
        public async Task CreatePostLike(string postId)
        {
            var userId = _httpContextAccessor.HttpContext?.Session.GetString("UserId")!;
            User? user = await _userService.GetUserByIdAsync(userId!)!;
            if (userId != null && user != null)
            {
                var result = await _postService.AddLikeToPostSeviceAsync(userId, postId);
                Post? post = await _postService.GetPostByIdServiceAsync(postId)!;
                User? author = await _userService.GetUserByIdAsync(post?.AuthorId!)!;
                if (post != null)
                {
                    await Clients.All.SendAsync("ReceiveLikePost", result, postId, post, user);
                    if (post.Likes?.Any(p => p.UserId == userId) ?? true)
                    {
                        await Clients.Client(author?.ConnectId!).SendAsync("ReceiveLikePostNotifyUser", user, author?.Id, post);
                    }
                }
            }
        }

        public async Task RecallMessage(string idMessage, string roomId, string senderId)
        {
            if (idMessage != null && roomId != null && senderId != null)
            {
                var result = await _messageService.RecallMessageByIdAsync(idMessage, senderId)!;
                await Clients.Group(roomId).SendAsync("ReceiverRecallMessage", result, senderId, idMessage);
            }
        }
        //
        public async Task RemoveMessageById(string idMessage, string roomId)
        {
            var userId = _httpContextAccessor.HttpContext?.Session.GetString("UserId")!;
            var user = await _userService.GetUserByIdAsync(userId)!;
            if (idMessage != null && user != null)
            {
                await _messageService.DeletedMessageByIdAsync(idMessage, roomId)!;
                await Clients.Client(user?.ConnectId!).SendAsync("ReceiverRemoveMessage", idMessage);
            }
        }
        //
        public async Task SendViewReel(string reelId, string viewerId)
        {
            var userId = _httpContextAccessor?.HttpContext?.Session.GetString("UserId");
            var user = await _userService.GetUserByIdAsync(userId!)!;
            if (reelId != null && viewerId != null)
            {
                var result = await _reelService.AddViewerToReel(reelId, viewerId)!;
                var reel = await _reelService.GetReelsByIdAsync(reelId)!;
                //await Clients.Client(user?.ConnectId!).SendAsync("ReceiverViewReel", result, reel);
                foreach(var v in reel?.ViewerIds!)
                {
                    var viewer = await _userService.GetUserByIdAsync(v)!;
                    await Clients.Client(viewer?.ConnectId!).SendAsync("ReceiverViewReel", result, reel);
                }
            }
        }
    }
}
