namespace JoyX.Forms
{
    public class UserInfoUpdateForm
    {
        public string? HoTen { get; set; }
        public IFormFile? UrlAnhDaiDien { get; set; }
        public IFormFile? UrlAnhBia { get; set; }
        public string? GioiTinh { get; set; }
        public DateOnly? NgaySinh { get; set; }
    }
}
