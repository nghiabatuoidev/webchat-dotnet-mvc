using JoyX.Forms;
using JoyX.Models;
using JoyX.Services;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel;

namespace JoyX.ViewComponents
{
    public class MessageListViewComponent : ViewComponent
    {
        private readonly RoomService _roomService;
        private readonly MessageService _messageService;
        public MessageListViewComponent(RoomService roomService, MessageService messageService)
        {
            _roomService = roomService;
            _messageService=messageService;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            List<ConversationInfoViewModel>? conversationInfoViewModels = await _roomService.GetRoomAllExistMessage();
            //
            var userId = HttpContext.Session.GetString("UserId");
            var rooms = await _roomService.GetAllRoomExistUser(userId!);
            var messages = await _messageService.GetMessageAll(rooms);
            ViewBag.Messages = messages;
            return View(conversationInfoViewModels);
        }
    }
}
