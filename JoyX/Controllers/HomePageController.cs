using JoyX.Filters;
using JoyX.Models;
using JoyX.Services;
using Microsoft.AspNetCore.Mvc;

namespace JoyX.Controllers
{
    [TypeFilter(typeof(TokenValidationFilter))]
    public class HomePageController : Controller
    {
        private readonly PostService _postService;
        private readonly IUserService _userService;
        private readonly FriendShipService _friendShipService;
        private readonly ReelService _reelService;

        public HomePageController(PostService postService, IUserService userService, FriendShipService friendShipService, ReelService reelService)
        {
            _postService = postService;
            _userService = userService;
            _friendShipService=friendShipService;   
            _reelService = reelService;
        }
        public async Task<IActionResult> Index()
        {
            var userId = HttpContext.Session.GetString("UserId");
            User? user = await _userService.GetUserByIdAsync(userId!)!;
            List<Post>? posts = await _postService.GetPostAllServiceAsync()!;
            List<User>? friends = await _friendShipService.FriendList()!;
            List<Reels>? reels = await _reelService.GetAllReelsAsync();
            posts?.Reverse();
            //thêm bản thân vào
            friends.Add(user);
            if(user  == null)
            {
                return View();
            }
            if (posts !=  null && friends != null || reels != null)
            {
                ViewBag.Posts = posts;
                ViewBag.Friends = friends;
                ViewBag.Reels = reels;
            }
            await _postService.AddViewerIdInPost(userId!)!;
            return View(user);
        }
    }
}
