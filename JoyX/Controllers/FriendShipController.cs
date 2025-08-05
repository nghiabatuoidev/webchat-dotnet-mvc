using JoyX.Filters;
using JoyX.Models;
using JoyX.Services;
using Microsoft.AspNetCore.Mvc;

namespace JoyX.Controllers
{
    [TypeFilter(typeof(TokenValidationFilter))]
    public class FriendShipController : Controller
    {
        private readonly FriendShipService _friendShipService;
        private readonly GroupService _groupService;
        private readonly RoomService _roomService;
        public FriendShipController(FriendShipService friendShipService, GroupService groupService, RoomService roomService)
        {
            _friendShipService = friendShipService;
            _groupService = groupService;
            _roomService = roomService;
        }
       
        [HttpPost]
        public async Task<IActionResult> AddFriend(string idReceiver)
        {
            try
            {
                await _friendShipService.AddFriend(idReceiver);
                return new JsonResult(true);
            }
            catch
            {
                return new JsonResult(false);
            }
        }
        [HttpPost]
        public async Task<IActionResult> RemoveFriend(string idReceiver)
        {
            try
            {
                FriendShip? friendShip = await _friendShipService.GetFriend(idReceiver)!;
                await _friendShipService.RemoveFriend(idReceiver);
                await _roomService.RemoveRoomById(friendShip?.Id!);
                return new JsonResult(true);
            }
            catch   
            {
                return new JsonResult(false);
            }
        }
        [HttpPost]
        public async Task<IActionResult> AcceptFriend(string idReceiver)
        {
            try
            {
                await _friendShipService.AcceptFriend(idReceiver);
                return new JsonResult(true);
            }
            catch
            {
                return new JsonResult(false);
            }
        }
        [HttpGet]
        public async Task<IActionResult> FindListFriendByName(string inputStringNameFriend)
        {
            List<User>? friends = await _friendShipService.FindListFriendByNameAsync(inputStringNameFriend)!;
            List<Group>? groups = await _groupService.FindGroupByNameAsync(inputStringNameFriend)!;
            if(friends?.Count > 0 || groups?.Count > 0)
            {
                return new JsonResult(new { Friends = friends, Groups = groups });
            }
            return new JsonResult(null);
        }
    }
}
