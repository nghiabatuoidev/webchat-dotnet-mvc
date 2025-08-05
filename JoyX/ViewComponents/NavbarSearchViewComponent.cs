using JoyX.Forms;
using JoyX.Models;
using JoyX.Services;
using Microsoft.AspNetCore.Mvc;

namespace JoyX.ViewComponents
{
    public class NavbarSearchViewComponent : ViewComponent
    {
        private readonly FriendShipService _friendShipService;
        public NavbarSearchViewComponent(FriendShipService friendShipService)
        {
            _friendShipService = friendShipService;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            List<User> users = await _friendShipService.FriendList();
            List<UserCustom> usersCustoms = new List<UserCustom>();
            foreach (var item in users)
            {
                UserCustom userCustom = new UserCustom()
                {
                    Id = item.Id,
                    HoTen = item.HoTen,
                    UrlAnhDaiDien = item.UrlAnhDaiDien
                };
                usersCustoms.Add(userCustom);
            }
            return View(usersCustoms);
        }
    }
}
