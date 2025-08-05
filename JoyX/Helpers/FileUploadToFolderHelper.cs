using JoyX.Forms;
using Microsoft.AspNetCore.Hosting;

namespace JoyX.Helpers
{
    public class FileUploadToFolderHelper
    {
        private readonly IWebHostEnvironment _webHostEnvironment;
        public FileUploadToFolderHelper(IWebHostEnvironment webHostEnvironment)
        {
            _webHostEnvironment = webHostEnvironment;
        }
        public async Task UserUploadImgToFolder(UserInfoUpdateForm userInfoUpdateForm)
        {
            // lấy file đường dẫn thư mục wwrrot tạo thư mục ở wwwroot
            string webRootPath = _webHostEnvironment.WebRootPath;
            // tạo thư mục lưu trữ tệp
            string pathFolder = Path.Combine(webRootPath, "UpLoadFile"); // Thư mục lưu trữ tệp
            if (!Directory.Exists(pathFolder))
            {
                Directory.CreateDirectory(pathFolder);
            }
            // Lấy tên file của path image
            string fileNameAnhDaiDien = Path.GetFileName(userInfoUpdateForm?.UrlAnhDaiDien?.FileName!);
            string fileNameAnhBia = Path.GetFileName(userInfoUpdateForm?.UrlAnhBia?.FileName!);
            
            if(fileNameAnhDaiDien != null)
            {
                // tạo đường dẫn đến file image
                string filePathAnHDaiDien = Path.Combine(pathFolder, fileNameAnhDaiDien);    
                //coppy image
                using (var fileStream = new FileStream(filePathAnHDaiDien, FileMode.Create))
                {
                    await userInfoUpdateForm!.UrlAnhDaiDien!.CopyToAsync(fileStream);
                }
            }
            if(fileNameAnhBia != null)
            {
                string filePathAnhBia = Path.Combine(pathFolder, fileNameAnhBia);
                using (var fileStream = new FileStream(filePathAnhBia, FileMode.Create))
                {
                    await userInfoUpdateForm!.UrlAnhBia!.CopyToAsync(fileStream);
                }
            }
        }
        public async Task GroupUploadImgToFolder(GroupCreateForm groupCreateForm)
        {
            string webRootPath = _webHostEnvironment.WebRootPath;
            // tạo thư mục lưu trữ tệp
            string pathFolder = Path.Combine(webRootPath, "UpLoadFile"); // Thư mục lưu trữ tệp
            if (!Directory.Exists(pathFolder))
            {
                Directory.CreateDirectory(pathFolder);
            }
            string fileNameAnhDaiDien = Path.GetFileName(groupCreateForm?.UrlAvatarGroup?.FileName!);
            if (fileNameAnhDaiDien != null)
            {
                // tạo đường dẫn đến file image
                string filePathAnHDaiDien = Path.Combine(pathFolder, fileNameAnhDaiDien);
                //coppy image
                using (var fileStream = new FileStream(filePathAnHDaiDien, FileMode.Create))
                {
                    await groupCreateForm!.UrlAvatarGroup!.CopyToAsync(fileStream);
                }
            }
        }
        public async Task CreatePostUploadImgToFolder(IFormFile UrlImg)
        {
            string webRootPath = _webHostEnvironment.WebRootPath;
            // tạo thư mục lưu trữ tệp
            string pathFolder = Path.Combine(webRootPath, "UpLoadFile"); // Thư mục lưu trữ tệp
            if (!Directory.Exists(pathFolder))
            {
                Directory.CreateDirectory(pathFolder);
            }
            string fileNameAnhDaiDien = Path.GetFileName(UrlImg?.FileName!);
            if (fileNameAnhDaiDien != null)
            {
                // tạo đường dẫn đến file image
                string filePathAnHDaiDien = Path.Combine(pathFolder, fileNameAnhDaiDien);
                //coppy image
                using (var fileStream = new FileStream(filePathAnHDaiDien, FileMode.Create))
                {
                    await UrlImg!.CopyToAsync(fileStream);
                }
            }
        }
    }
}
