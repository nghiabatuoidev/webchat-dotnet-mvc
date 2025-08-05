using JoyX.BackGroundServices;
using JoyX.Helpers;
using JoyX.Hubs;
using JoyX.MongoDb;
using JoyX.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Owl.reCAPTCHA;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

//Mongodb
builder.Services.Configure<MongoDBSettings>(
builder.Configuration.GetSection("MongoDB"));
//Services
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IAccountService, AccountService>();
builder.Services.AddScoped<EmailServices>();
builder.Services.AddScoped<IJwtService, JwtService>();
builder.Services.AddScoped<FriendShipService>();
builder.Services.AddScoped<GroupService>();
builder.Services.AddScoped<RoomService>();
builder.Services.AddScoped<MessageService>();
builder.Services.AddScoped<PostService>();
builder.Services.AddScoped<LikeService>();
builder.Services.AddScoped<CommentService>();
builder.Services.AddScoped<ReelService>();
builder.Services.AddScoped<ReelBackGroundService>();
//
//builder.Services.AddreCAPTCHAV2(x =>
//{
//    x.SiteKey = "6Lc9ApAqAAAAAAnz38gSGM0XnEaBFJrvxsDbcQL5";
//    x.SiteSecret = "6Lc9ApAqAAAAAFM8nifLPhqM5vg4NohRc8KV7tfm";
//});
//
builder.Services.AddHttpContextAccessor();
//Helpers
builder.Services.AddScoped<FileUploadToFolderHelper>();
//JsonWebToken
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
        .AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = builder.Configuration["Jwt:Issuer"],
                ValidAudience = builder.Configuration["Jwt:Audience"],
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
            };
        });

//
builder.Services.AddDistributedMemoryCache(); // Lựa chọn lưu trữ dữ liệu Session trong bộ nhớ
builder.Services.AddSession();
builder.Services.AddSignalR();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseSession();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");

app.MapHub<ChatHub>("/chatHub");

app.Run();
