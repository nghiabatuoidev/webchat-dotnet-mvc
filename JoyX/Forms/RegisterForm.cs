using System.ComponentModel.DataAnnotations;

namespace JoyX.Forms
{
    public class RegisterForm
    {
        [Required(ErrorMessage = "Số điện thoại không được để trống")]
        [RegularExpression(@"^[0-9]{10,}$", ErrorMessage = "Số điện thoại phải có đúng 10 chữ số và không chứa kí tự")]
        public string? PhoneNumber { get; set; }
        [Required(ErrorMessage = "Mật khẩu không được để trống!")]
        [MinLength(6, ErrorMessage = "Mật khẩu phải có ít nhất 6 ký tự")]
        public string? Password { get; set; }
        public string? PasswordAgain { get; set; }
    }
}
