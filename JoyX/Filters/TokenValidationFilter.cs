using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using JoyX.Services; // Import namespace của dịch vụ cần sử dụng
namespace JoyX.Filters
{

    public class TokenValidationFilter : IAuthorizationFilter
    {
        private readonly IJwtService _jwtService;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public TokenValidationFilter(IJwtService jwtService, IHttpContextAccessor httpContextAccessor)
        {
            _jwtService = jwtService;
            _httpContextAccessor=httpContextAccessor;
        }

        public void OnAuthorization(AuthorizationFilterContext context)
        {
            string token = context.HttpContext.Request.Cookies["Token"]!; // Thay "YourCookieName" bằng tên của cookie chứa token của bạn.

            if (string.IsNullOrEmpty(token) || !_jwtService.VerifyToken(token))
            {
                context.Result = new UnauthorizedResult();
            }
        }
    }

}