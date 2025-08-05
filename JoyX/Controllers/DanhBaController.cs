using JoyX.Filters;
using JoyX.Forms;
using JoyX.Helpers;
using JoyX.Models;
using JoyX.Services;
using Microsoft.AspNetCore.Mvc;

namespace JoyX.Controllers
{
    [TypeFilter(typeof(TokenValidationFilter))]
    [Route("user")]
    public class DanhBaController : Controller
    {
        private readonly FriendShipService _friendShipService;
        private readonly GroupService _groupService;
        private readonly FileUploadToFolderHelper _fileUploadToFolderHelpers;
        private readonly RoomService _roomService;
        public DanhBaController(FriendShipService friendShipService, GroupService groupService, FileUploadToFolderHelper fileUploadToFolderHelper, RoomService roomService)
        {
            _friendShipService = friendShipService;
            _groupService = groupService;
            _fileUploadToFolderHelpers = fileUploadToFolderHelper;
            _roomService=roomService;
        }
        //
        [Route("danhba/friend")]
        public async Task<IActionResult> Friend()
        {
            try
            {
                List<User> users = await _friendShipService.FriendList();
                List<UserCustom> userCustoms = new List<UserCustom>();
                foreach (var item in users)
                {
                    UserCustom userCustom = new UserCustom()
                    {
                        Id = item.Id,
                        HoTen = item.HoTen,
                        UrlAnhBia = item.UrlAnhBia,
                        UrlAnhDaiDien = item.UrlAnhDaiDien,
                        GioiTinh = item.GioiTinh,
                        NgaySinh = item.NgaySinh,
                        Role = item.Role
                    };
                    userCustoms.Add(userCustom);
                }
                return View(userCustoms);
            }
            catch
            {
                return View();
            }
        }
        //
        [Route("danhba/loimoiketban")]
        public async Task<IActionResult> LoiMoiKetban()
        {
            var userId = HttpContext.Session.GetString("UserId");
            RequestAndInvitationFriendForm requestAndInvitationFriendForm = await _friendShipService.InvitationAndRequestFriendList(userId);

            return View(requestAndInvitationFriendForm);
        }
        //
        [Route("danhba/group")]
        public async Task<IActionResult> Group()
        {
           GroupJoinRequestStatus groupJoinRequestStatus = await _groupService.GetGroupAll();
            return View(groupJoinRequestStatus);
        }

        [HttpPost]
        [Route("CreateGroup")]
        public async Task<IActionResult> CreateGroup([FromForm] GroupCreateForm groupCreateForm)
        {
            await _fileUploadToFolderHelpers.GroupUploadImgToFolder(groupCreateForm);
            await _groupService.CreateGroupServiceAsync(groupCreateForm);
            return RedirectToAction("Group");
        }
        [HttpGet]
        [Route("LeftGroupById")]
        public async Task<IActionResult> LeftGroupById(string groupId)
        {
            if(groupId != null)
            {
                await _groupService.LeftGroupServiceAsync(groupId);
                await _roomService.LeftRoomService(groupId);
            }
            return RedirectToAction("Chat", "Chat");
        }
        [HttpGet]
        [Route("RemoveGroupById")]
        public async Task<IActionResult> RemoveGroupById(string groupId)
        {
            if (groupId != null)
            {
                await _groupService.RemoveGroupByIdAsync(groupId);
                await _roomService.RemoveRoomById(groupId);
            }
            return RedirectToAction("Chat", "Chat");
        }
        [HttpPost]
        [Route("UpdateGroup")]
        public async Task<IActionResult> UpdateGroup(string groupId, [FromForm] GroupCreateForm groupCreateForm)
        {

            await _fileUploadToFolderHelpers.GroupUploadImgToFolder(groupCreateForm);
            await _groupService.UpdateGroupServiceAsync(groupId, groupCreateForm);
            await _roomService.AddMemberToRoomAsync(groupCreateForm.MembersId!, groupId);

            return RedirectToAction("Chat", "Chat", new { idReceiver = groupId });
        }
        
    }
}
