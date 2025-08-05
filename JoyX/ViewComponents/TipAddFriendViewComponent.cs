using JoyX.Forms;
using JoyX.Models;
using JoyX.Services;
using Microsoft.AspNetCore.Mvc;

namespace JoyX.ViewComponents
{
    public class TipAddFriendViewComponent : ViewComponent
    {
        private readonly IUserService _userService;
        private readonly FriendShipService _friendShipService;
        public TipAddFriendViewComponent(IUserService userService, FriendShipService friendShipService)
        {
            _userService = userService;
            _friendShipService=friendShipService;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var userRoot = await _userService.GetUserByHttpContextUser();
            var users = await _userService.GetListUserAsync()!;
            List<User>? friends = await _friendShipService.FriendList()!;
            var listUserAdminsNoAccept = new List<User>();
            var listUserAdminsRequested = new List<User>();
            foreach (var user in users)
            {
                if (user.Role == "Admin" && user.Id != userRoot.Id && !(friends.Any(f => f.Id == user?.Id)))
                {
                    var isCheckFriendShipExist = await _friendShipService.CheckFriendShipExist(user?.Id!);
                    if(isCheckFriendShipExist == -1)
                    {
                        listUserAdminsNoAccept.Add(user!);
                    }
                    else if(isCheckFriendShipExist == 1)
                    {
                        listUserAdminsRequested.Add(user!);
                    }
                }
            }
           if(listUserAdminsNoAccept != null)
            {
                ViewBag.ListUserAdminsNoAccept = listUserAdminsNoAccept;
            }
           if(listUserAdminsRequested != null)
            {
                ViewBag.ListUserAdminsRequested = listUserAdminsRequested;
            }
            return View(users);
        }
    }
}
