using JoyX.Filters;
using JoyX.Forms;
using JoyX.Helpers;
using JoyX.Models;
using JoyX.Services;
using Microsoft.AspNetCore.Mvc;

namespace JoyX.Controllers
{
    [TypeFilter(typeof(TokenValidationFilter))]
    public class Reel : Controller
    {
        private readonly PostService _postService;
        private readonly ReelService _reelService;
        private readonly IUserService _userService;
        private readonly FileUploadToFolderHelper _fileUploadToFolderHelper;
        public Reel(PostService postService, FileUploadToFolderHelper fileUploadToFolderHelper, IUserService userService, ReelService reelService)
        {
            _postService = postService;
            _fileUploadToFolderHelper = fileUploadToFolderHelper;
            _userService=userService;
            _reelService = reelService;
        }
        [HttpPost]
        public async Task<IActionResult> CreateReel([FromForm] ReelViewModel reelViewModel)
        {
            if(ModelState.IsValid)
            {
                User user = await _userService.GetUserByHttpContextUser();
                reelViewModel.User = user;
                await _fileUploadToFolderHelper.CreatePostUploadImgToFolder(reelViewModel?.Image!);
                await _reelService.CreateReel(reelViewModel!);
            }
            return RedirectToAction("Index", "HomePage");
        }
    }
}
