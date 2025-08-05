using JoyX.Filters;
using JoyX.Helpers;
using Microsoft.AspNetCore.Mvc;

namespace JoyX.Controllers
{
    [TypeFilter(typeof(TokenValidationFilter))]
    public class MessageController : Controller
    {
        private readonly FileUploadToFolderHelper _fileUploadToFolderHelper;
        public MessageController(FileUploadToFolderHelper fileUploadToFolderHelper)
        {
            _fileUploadToFolderHelper = fileUploadToFolderHelper;
        }
        [HttpPost]
        public async Task<IActionResult> SaveImgMessageToFolder(IFormFile file)
        {
            try
            {
                // Kiểm tra xem tệp tin có tồn tại hay không
                if (file == null || file.Length == 0)
                {
                    return BadRequest("File is null or empty.");
                }

                // Thực hiện xử lý lưu trữ ảnh
                await _fileUploadToFolderHelper.CreatePostUploadImgToFolder(file);

                // Nếu mọi thứ diễn ra thành công, trả về một phản hồi ổn định
                return Ok(new { message = "Image saved successfully." });
            }
            catch (Exception ex)
            {
                // Nếu có lỗi, trả về một phản hồi lỗi
                return StatusCode(500, new { message = $"An error occurred: {ex.Message}" });
            }
        }
    }
}
