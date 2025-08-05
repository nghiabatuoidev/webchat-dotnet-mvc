using JoyX.Models;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using JoyX.MongoDb;
using JoyX.Forms;
using System.Security.Claims;

namespace JoyX.Services;

public class UserService : IUserService
{
    private readonly IMongoCollection<User> _usersCollection;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public UserService(IOptions<MongoDBSettings> mongoDbSettings, IHttpContextAccessor httpContextAccessor)
    {
        var mongoClient = new MongoClient(
                mongoDbSettings.Value.ConnectionString);

        var mongoDatabase = mongoClient.GetDatabase(
                 mongoDbSettings.Value.DatabaseName);

        _usersCollection = mongoDatabase.GetCollection<User>(
                mongoDbSettings.Value.UsersCollectionName);
        //
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<User>? GetUserByIdAsync(string id)
    {
        User user = await _usersCollection.Find(x => x.Id == id).FirstOrDefaultAsync();
        return user;
    }
    public async Task<User> GetUserByHttpContextUser()
    {
        var userId = _httpContextAccessor!.HttpContext!.User.FindFirstValue(ClaimTypes.NameIdentifier);
        User user = await _usersCollection.Find(x => x.Id == userId).FirstOrDefaultAsync();
        return user;
    }
    public async Task<List<User>>? GetListUserAsync()
    {
        List<User> users = await _usersCollection.Find(_ => true).ToListAsync();
        return users;
    }
    public async Task UpdateUserInfor(UserInfoUpdateForm userInfoUpdateForm)
    {
        if (userInfoUpdateForm == null)
        {
            throw new Exception("Không tìm thấy giá trị đầu vào!");
        }
        var userId = _httpContextAccessor!.HttpContext!.User.FindFirstValue(ClaimTypes.NameIdentifier);
        var filter = Builders<User>.Filter.Eq(u => u.Id, userId);
        var update = Builders<User>.Update
        .Set("UpdatedAt", DateTime.Now);

        if (!string.IsNullOrEmpty(userInfoUpdateForm.HoTen))
        {
            update = update.Set("HoTen", userInfoUpdateForm.HoTen);
        }

        if (userInfoUpdateForm.UrlAnhDaiDien != null)
        {
            update = update.Set("UrlAnhDaiDien", userInfoUpdateForm.UrlAnhDaiDien.FileName);
        }

        if (userInfoUpdateForm.UrlAnhBia != null)
        {
            update = update.Set("UrlAnhBia", userInfoUpdateForm.UrlAnhBia.FileName);
        }

        if (userInfoUpdateForm.NgaySinh != null)
        {
            update = update.Set("NgaySinh", userInfoUpdateForm.NgaySinh);
        }

        if (userInfoUpdateForm.GioiTinh != null)
        {
            update = update.Set("GioiTinh", userInfoUpdateForm.GioiTinh);
        }

        // Thêm các lệnh update cho các trường thông tin khác nếu cần

        await _usersCollection.UpdateOneAsync(filter, update);
    }
    public async Task<User> FindUserByPhone(string searchPhone)
    {
        var filter = Builders<User>.Filter.Eq(x => x.PhoneNumber, searchPhone);
        User user = await _usersCollection.Find(filter).FirstOrDefaultAsync();
        if (user == null)
        {
            throw new Exception("Người dùng chưa đăng ký tài khoản bằng số điện thoại này!");
        }
        return user;
    }
    //lưu trạng thái online 
    public async Task UpdateUserConnectId(string connectionId)
    {
        var userId = _httpContextAccessor!.HttpContext!.Session.GetString("UserId");
        var user = await GetUserByIdAsync(userId!)!;
        if (connectionId != null && user != null)
        {
            //string? connectionId = _httpContextAccessor!.HttpContext!.Session.GetString("connectionId");

            if (user.ConnectId != connectionId)
            {
                var filter = Builders<User>.Filter.Eq(u => u.Id, user?.Id);
                var update = Builders<User>.Update.Set("ConnectId", connectionId!);
                // Thêm các lệnh update cho các trường thông tin khác nếu cần
                await _usersCollection.UpdateOneAsync(filter, update);
            }
        }
    }
    //
    public async Task<int?>? UpdateProfileUserInfo(ProfileInforUser profileInforUser)
    {
        var userId = _httpContextAccessor?.HttpContext?.Session.GetString("UserId");
        var user = await GetUserByIdAsync(userId!)!;
        if (user != null)
        {
            var filter = Builders<User>.Filter.Eq(u => u.Id, user.Id); // Tìm người dùng dựa trên ID
            var update = Builders<User>.Update.Set("UpdatedAt", DateTime.Now);
            if (profileInforUser.Work != null)
            {
                update = update.Set(u => u.Work, profileInforUser.Work);
            }
            if(profileInforUser.Address != null)
            {
                update = update.Set(u => u.Address, profileInforUser.Address);
            }
            if (profileInforUser.Relationship != null)
            {
                update = update.Set(u => u.Relationship, profileInforUser.Relationship);
            }
            if (profileInforUser.UrlAnhNoiBat != null)
            {
                update = update.Set(u => u.UrlAnhNoiBat, profileInforUser.UrlAnhNoiBat.FileName);
            }
            // Cập nhật thuộc tính địa chỉ
            var updateResult = await _usersCollection.UpdateOneAsync(filter, update);
            if (updateResult.IsModifiedCountAvailable && updateResult.ModifiedCount == 1)
            {
                return 0;
            }
            else
            {
                return -1;
            }
        }
        return null;
    }
}
