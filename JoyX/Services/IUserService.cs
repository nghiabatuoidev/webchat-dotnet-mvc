using JoyX.Forms;
using JoyX.Models;

namespace JoyX.Services
{
    public interface IUserService
    {
        public Task<User>? GetUserByIdAsync(string id);
        public Task<List<User>>? GetListUserAsync();
        public Task UpdateUserInfor(UserInfoUpdateForm userInfoUpdateForm);
        public Task<int?>? UpdateProfileUserInfo(ProfileInforUser profileInforUser);
        public Task<User> GetUserByHttpContextUser();
        public Task<User> FindUserByPhone(string searchPhone);

        public Task UpdateUserConnectId(string connectionId);
    }
}
