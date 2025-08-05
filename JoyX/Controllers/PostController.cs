using JoyX.Filters;
using JoyX.Forms;
using JoyX.Helpers;
using JoyX.Models;
using JoyX.Services;
using Microsoft.AspNetCore.Mvc;

namespace JoyX.Controllers
{
    [TypeFilter(typeof(TokenValidationFilter))]
    public class PostController : Controller
    {
        private readonly PostService _postService;
        private readonly IUserService _userService;
        private readonly FileUploadToFolderHelper _fileUploadToFolderHelper;
        public PostController(PostService postService, FileUploadToFolderHelper fileUploadToFolderHelper, IUserService userService)
        {
            _postService = postService;
            _fileUploadToFolderHelper = fileUploadToFolderHelper;
            _userService=userService;
        }
        [HttpPost]
        public async Task<IActionResult> CreatePost([FromForm] PostViewModel postViewModel)
        {
            var userId = HttpContext.Session.GetString("UserId");
            if (ModelState.IsValid)
            {
                if (postViewModel == null)
                {
                    return RedirectToAction("Profile", "User");
                }
               if(postViewModel?.UrlImage?.Count > 0)
                {
                    foreach (var i in postViewModel.UrlImage!)
                    {
                        await _fileUploadToFolderHelper.CreatePostUploadImgToFolder(i!);
                    }
                }
                await _postService.CreatePostServiceAsync(postViewModel!);
                return RedirectToAction("Profile", "User", new { userId });
            }
            return RedirectToAction("Profile", "User", new { userId });
        }
        //
        [HttpPost]
        public async Task<IActionResult> UpdatePost(string postId, [FromForm] PostViewModel postViewModel)
        {
            var userId = HttpContext.Session.GetString("UserId");
            if (ModelState.IsValid)
            {
                if (postViewModel == null)
                {
                    return RedirectToAction("Profile", "User");
                }
                if (postViewModel?.UrlImage?.Count > 0)
                {
                    foreach (var i in postViewModel.UrlImage!)
                    {
                        await _fileUploadToFolderHelper.CreatePostUploadImgToFolder(i!);
                    }
                }
                await _postService.UpdatePostServiceByIdAsync(postId,postViewModel!);
                return RedirectToAction("Profile", "User", new { userId });
            }
            return RedirectToAction("Profile", "User", new { userId });
        }
        //comment
        [HttpPost]
        public async Task<IActionResult> LoadCommentPost(string postId, string userId)
        {
            var user = await _userService.GetUserByIdAsync(userId)!;
            var post = await _postService.GetPostByIdServiceAsync(postId)!;
            if (user == null || post == null)
            {
                return PartialView("Partials/_ModalPostComment");
            }
            ViewBag.Post = post;
            return PartialView("Partials/_ModalPostComment", user);
        }
        //remove post by id
        [HttpPost]
        public async Task<ActionResult<bool>> RemovePostById(string postId)
        {
            var result = await _postService.RemovePostByIdAsync(postId);
            if(result == 0)
            {
                return true;
            }else
            {
                return false;
            }
        }
    }
}
