
using JoyX.Filters;
using JoyX.Forms;
using JoyX.Helpers;
using JoyX.Models;
using JoyX.Services;
using Microsoft.AspNetCore.Mvc;


namespace JoyX.Controllers
{
    [TypeFilter(typeof(TokenValidationFilter))]
    public class UserController : Controller
    {
        private readonly IUserService _userService;
        private readonly FriendShipService _friendShipService;
        private readonly FileUploadToFolderHelper _fileUploadToFolderHelpers;
        private readonly PostService _postService;
        private readonly LikeService _likeService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        public UserController(IUserService userService, FriendShipService friendShipService, FileUploadToFolderHelper fileUploadToFolderHelper, PostService postService, LikeService likeService, IHttpContextAccessor httpContextAccessor)
        {
            _userService = userService;
            _fileUploadToFolderHelpers = fileUploadToFolderHelper;
            _friendShipService = friendShipService;
            _postService=postService;
            _likeService=likeService;
            _httpContextAccessor = httpContextAccessor;
        }
        [HttpGet]
        public async Task<IActionResult> Profile(string userId)
        {
            User? user = await _userService.GetUserByIdAsync(userId)!;
            List<Post>? posts = await _postService.GetPostAllByIdUserServiceAsync(userId);
            List<User>? friends = await _friendShipService.FriendList();

            if (user == null || posts == null)
            {
                return View();
            }
            posts?.Reverse();
            ViewBag.Posts = posts;
            ViewBag.Friends = friends;

            var isCheckFriendShipExist = await _friendShipService.CheckFriendShipExist(user?.Id!);
            ViewBag.IsCheckFriendExist = isCheckFriendShipExist;
            return View(user);
        }
        [HttpPost]
        public async Task<IActionResult> UpdateInfoUser(UserInfoUpdateForm userInfoUpdateForm)
        {
            var userId = _httpContextAccessor.HttpContext?.Session.GetString("UserId");
            try
            {
                if (ModelState.IsValid)
                {
                    // thực hiện lấy file upload lưu vào folder
                    await _fileUploadToFolderHelpers.UserUploadImgToFolder(userInfoUpdateForm);
                    //
                    await _userService.UpdateUserInfor(userInfoUpdateForm)!;
                    return RedirectToAction("Profile", "User", new { userId });
                }
                return RedirectToAction("Profile", "User", new { userId });
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = ex.Message;
                return RedirectToAction("Profile", "User", new { userId });
            }
        }
        [HttpPost]
        public async Task<IActionResult> UpdateProfileUserInfo([FromForm] ProfileInforUser profileInforUser)
        {
            try
            {
                var userId = _httpContextAccessor.HttpContext?.Session.GetString("UserId");
                if (ModelState.IsValid)
                {
                    var urlAnhNoiBatfile = Request.Form.Files["file"];
                    if (urlAnhNoiBatfile != null && urlAnhNoiBatfile.Length > 0)
                    {
                        // thực hiện lấy file upload lưu vào folder
                        await _fileUploadToFolderHelpers.CreatePostUploadImgToFolder(urlAnhNoiBatfile);
                        profileInforUser.UrlAnhNoiBat = urlAnhNoiBatfile;
                    }
                    var result = await _userService.UpdateProfileUserInfo(profileInforUser)!;
                    return RedirectToAction("Profile", "User", new { userId });
                }
                return RedirectToAction("Profile", "User", new { userId });
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = ex.Message;
                return RedirectToAction("Profile", "User");
            }
        }
        //xử dụng ajax để không load lại trang và chuyển trang chuyển dữ liệu qua api
        [HttpPost]
        public async Task<IActionResult> FindUserByPhone(string numberPhone)
        {
            try
            {
                User user = await _userService.FindUserByPhone(numberPhone);
                //thực hiện check người này có phải bạn bè hay không để trả về trạng thái button ở partial
                var isCheckFriendShipExist = await _friendShipService.CheckFriendShipExist(user?.Id!);
                ViewBag.IsCheckFriendExist = isCheckFriendShipExist;
                return PartialView("Partials/_UserSearchPartialByPhone", user); // Trả về mã lỗi 404 nếu không tìm thấy người dùng
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = ex.Message;
                return PartialView("Partials/_UserSearchPartialByPhone");
            }
        }

    }
}
