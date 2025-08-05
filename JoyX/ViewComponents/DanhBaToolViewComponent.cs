using JoyX.Forms;
using JoyX.Models;
using JoyX.Services;
using Microsoft.AspNetCore.Mvc;

namespace JoyX.ViewComponents
{
    public class DanhBaToolViewComponent : ViewComponent
    {
        private readonly FriendShipService _friendShipService;
        public DanhBaToolViewComponent(FriendShipService friendShipService)
        {
            _friendShipService = friendShipService;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var userId = HttpContext.Session.GetString("UserId");
            RequestAndInvitationFriendForm requestAndInvitationFriendForm = await _friendShipService.InvitationAndRequestFriendList(userId!);
            return View(requestAndInvitationFriendForm);
        }
    }
}
