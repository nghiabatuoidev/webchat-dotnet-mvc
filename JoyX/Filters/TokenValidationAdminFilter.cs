using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using JoyX.Services; // Import namespace của dịch vụ cần sử dụng
using System.Security.Claims;

namespace JoyX.Filters
{

    public class TokenValidationAdminFilter : IAuthorizationFilter
    {
        private readonly IJwtService _jwtService;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public TokenValidationAdminFilter(IJwtService jwtService, IHttpContextAccessor httpContextAccessor)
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
            var roleClaim = _httpContextAccessor!.HttpContext!.User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role);
            if(roleClaim?.Value != "Admin")
            {
                context.Result = new UnauthorizedResult();
            }
        }
    }

}