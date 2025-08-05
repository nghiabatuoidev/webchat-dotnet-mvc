
using JoyX.Models;
using JoyX.Services;
using JoyX.Forms;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using JoyX.Hubs;
using Owl.reCAPTCHA.v2;
using Owl.reCAPTCHA;
using Microsoft.IdentityModel.Tokens;

namespace JoyX.Controllers
{
    public class AccountController : Controller
    {
        private readonly EmailServices _emailServices;
        private readonly IAccountService _accountService;
        private readonly IJwtService _jwtService;
        private readonly IHubContext<ChatHub> _hubContext;
        private readonly IUserService _userService;
        private readonly FriendShipService _friendShipService;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public AccountController(EmailServices emailServices, IAccountService accountService, IJwtService jwtService, IHubContext<ChatHub> hubContext, IUserService userService, IHttpContextAccessor httpContextAccessor, FriendShipService friendShipService)
        {
            _emailServices = emailServices;
            _accountService=accountService;
            _jwtService=jwtService;
            _hubContext=hubContext;
            _userService=userService;
            _httpContextAccessor=httpContextAccessor;
             _friendShipService=friendShipService;

           
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Login([FromForm] LoginForm loginForm)
        {
            try
            {
                //if (loginForm.Captcha.IsNullOrEmpty())
                //{
                //    ViewBag.recaptchaFail = "Invalid captcha";
               
                //}

                //var response = await _siteVerify.Verify(new reCAPTCHASiteVerifyRequest
                //{
                //    Response = loginForm.Captcha,
                //    RemoteIp = HttpContext.Connection.RemoteIpAddress.ToString()
                //});
              
                //if (response.Success == false)
                //{
                //    ViewBag.recaptchaFail = "Invalid captcha";
                //    return View();
            
                //}
                // kiểm tra cái form xem hợp lệ hay không
                if (ModelState.IsValid)
                {
                    //kiểm tra so dien thoai có tồn tại hay chưa 
                    var isPhoneExist = await _emailServices.CheckPhoneExistAsync(loginForm.PhoneNumber!);
                    if (isPhoneExist == false)
                    {
                        ViewBag.LoginPhone = "Số điện thoại không tồn tại!";
                        return View();
                    }
                    User user = await _accountService.LoginAsync(loginForm)!;
                    var accessToken = _jwtService.GenerateAccesstoken(user);

                    //cấu hình cookie
                    var cookieOptions = new CookieOptions
                    {
                        HttpOnly = true, // Ngăn JavaScript truy cập cookie
                        SameSite = SameSiteMode.Strict,
                        Expires = DateTime.UtcNow.AddHours(1) // Đặt thời hạn của cookie
                    };
                    // lưu accesstoken vào cookie => dùng để phân quyền
                    Response.Cookies.Append("Token", accessToken, cookieOptions);
                    // lưu userId vào sesstion => xác thực online
                    HttpContext.Session.SetString("UserId", user?.Id!);
                    return RedirectToAction("Index", "HomePage");
                }
                return View(loginForm);
            }
            catch (Exception ex)
            {
                ViewBag.LoginPassword = ex.Message;
                return View();
            }
        }
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Register([FromForm] RegisterForm registerForm)
        {
            try
            {
                //kiểm tra model có hợp lệ hay không
                if(ModelState.IsValid)
                {
                    //check kiểm tra số điện thoại có tồn tại hay chưa
                    bool isPhoneExist = await _emailServices.CheckPhoneExistAsync(registerForm.PhoneNumber);
                    //nếu số điện thoại chưa tồn tại thực hiện đăng kí
                    if (!isPhoneExist)
                    {
                        bool isRegister = await _accountService.RegisterAsync(registerForm)!;
                        if (isRegister == false)
                        {
                            ViewBag.isRegister = "Đăng ký thất bại!";
                            return View();
                        }
                        ViewBag.isRegister = "Đăng ký thành công!";
                        return RedirectToAction("Login", "Account");
                    }
                    //nếu số điện thoại đã tồn tại trả ra thông báo
                    ViewBag.RegisterPhone = "Số điện thoại đã tồn tại!";
                    return View();
                }
                return View(registerForm);
            }
            catch (Exception ex)
            {
                ViewBag.RegisterPassword = ex.Message;
                return View();
            }
        }
    
        public IActionResult Logout()
        {
            Response.Cookies.Delete("Token");
            _httpContextAccessor!.HttpContext!.Session.Remove("connectionId");
            return RedirectToAction("Login", "Account");
        }
    }
}

//6Lc9cNQpAAAAAA7HYe7oIbSImjIadc-qeSmdTIYG
//6Lc9cNQpAAAAAAH_jTqFRTVdRDh-gJgU9-MTbvaRy