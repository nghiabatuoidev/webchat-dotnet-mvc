using JoyX.Forms;
using JoyX.Models;
using JoyX.Services;
using Microsoft.AspNetCore.Mvc;

namespace JoyX.ViewComponents
{
    public class HeaderNavbarViewComponent : ViewComponent
    {
        private readonly IUserService _userService;
        private readonly FriendShipService _friendShipService;
        private readonly MessageService _messageService;
        private readonly RoomService _roomService;
        private readonly PostService _postService;
        public HeaderNavbarViewComponent(IUserService userService, FriendShipService friendShipService, MessageService messageService, RoomService roomService, PostService postService)
        {
            _userService = userService;
            _friendShipService=friendShipService;
            _messageService=messageService;
            _roomService=roomService;
            _postService=postService;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            User user = await _userService.GetUserByHttpContextUser();
            // đếm số lần chưa xem tin nhắn
            var userId = HttpContext.Session.GetString("UserId");
            RequestAndInvitationFriendForm requestAndInvitationFriendForm = await _friendShipService.InvitationAndRequestFriendList(userId!);
            if (requestAndInvitationFriendForm != null)
            {
                ViewBag.RequestAddFriends = requestAndInvitationFriendForm.InvitationFriends;
            }
            var countMessageNoRead = 0;
            var rooms = await _roomService.GetAllRoomExistUser(userId!);
            var messages = await _messageService.GetMessageAll(rooms);
            if (messages != null)
            {   
                foreach (var mess in messages)
                {
                    // Kiểm tra xem ViewerIds không chứa userId và Sender.Id không phải là userId
                    if (!mess.ViewerIds!.Contains(userId!) && mess.Sender!.Id != userId)
                    {
                        countMessageNoRead++;
                    }
                }
            }
            ViewBag.CountMessageNoRead = countMessageNoRead;
            // đếm số lần chưa xem bài viết
            var countPostNoRead = 0;
            var posts = await _postService.GetAllPostFriend()!;
            foreach (var post in posts)
            {
                if (!(post.ViewerIds!.Contains(userId!)))
                {
                    countPostNoRead++;
                }
            }
            ViewBag.CountPostNoRead = countPostNoRead;
            //
            var postsOfUsers = await _postService.GetPostAllByIdAsync(userId!);
            var friends = await _friendShipService.FriendList();
            //
            var countLikeAndCommnetAllPostOfUser = 0;
            foreach(var p in postsOfUsers!)
            {
                foreach(var comment in p?.Comments!)
                {
                    if(comment.User?.Id  != userId)
                    {
                        countLikeAndCommnetAllPostOfUser++;
                    }
                }
                foreach (var comment in p?.Likes!)
                {
                    if (comment.UserId  != userId)
                    {
                        countLikeAndCommnetAllPostOfUser++;
                    }
                }
            }
            ViewBag.CountLikeAndCommnetAllPostOfUser = countLikeAndCommnetAllPostOfUser;
            if (postsOfUsers != null && friends != null)
            {
                ViewBag.PostsOfUsers = postsOfUsers;
                ViewBag.Friends = friends;
            }
            //

            return View(user);
        }
    }
}
