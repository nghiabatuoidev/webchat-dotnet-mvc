using JoyX.Forms;
using JoyX.Models;
using JoyX.MongoDb;
using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;



namespace JoyX.Services
{
    public class GroupService
    {
        private readonly IMongoCollection<Group> _groupCollection;
        private readonly IUserService _userService;
        public GroupService(IOptions<MongoDBSettings> mongoDbSettings, IUserService userService)
        {
            var mongoClient = new MongoClient(
                    mongoDbSettings.Value.ConnectionString);

            var mongoDatabase = mongoClient.GetDatabase(
                     mongoDbSettings.Value.DatabaseName);

            _groupCollection = mongoDatabase.GetCollection<Group>(
                    mongoDbSettings.Value.GroupsCollectionName);
            //
            _userService = userService;
        }
        public async Task<Group> GetGroupById(string idGroup)
        {
            var filter = Builders<Group>.Filter.Eq(x => x.Id, idGroup);
            var group = await _groupCollection.Find(filter).FirstOrDefaultAsync();
            return group;
        }
        public async Task<GroupJoinRequestStatus> GetGroupAll()
        {
            // lấy ra thông tin user đang đăng nhập
            var user = await _userService.GetUserByHttpContextUser();
            //lấy ra tất cả thông tin group 
            var groups = await _groupCollection.Find(new BsonDocument()).ToListAsync();
            //lấy ra group mà user đã tham gia và đang chờ phê duyệt để tham gia
            List<Group>? groupRequestJoins = new List<Group>();
            List<Group>? groupInvitationJoins = new List<Group>();
            List<Group>? groupJoineds = new List<Group>();

            foreach (var group in groups)
            {
                if (user.Id == group.LeaderId)
                {
                    groupJoineds.Add(group);
                }
                else
                {
                    foreach (var item in group.Members!)
                    {
                        //nếu user đang đăng nhập là trưởng nhóm hoặc trong nhóm có chứa user và user này chưa rời nhóm
                        if (item.Member?.Id == user.Id && item.IsAccepted == true  && item.IsInvitationJoin == false && item.IsLeft == false)
                        {
                            groupJoineds.Add(group);
                        }
                        if (item.Member?.Id == user.Id && item.IsAccepted == false && item.IsInvitationJoin == false && item.IsLeft == false)
                        {
                            groupRequestJoins.Add(group);
                        }
                        if (item.Member?.Id == user.Id && item.IsAccepted == false && item.IsInvitationJoin == true && item.IsLeft == false)
                        {
                            groupInvitationJoins.Add(group);
                        }
                    }
                }
            }
            return new GroupJoinRequestStatus { GroupRequestJoin = groupRequestJoins, GroupJoined = groupJoineds, GroupInvitationJoin = groupInvitationJoins };
        }
        public async Task CreateGroupServiceAsync(GroupCreateForm groupCreateForm)
        {
            User user = await _userService.GetUserByHttpContextUser();
            //khởi tạo 1 list quan hệ của thành viên
            List<GroupMemberRelationShip> memberGroupRelationShips = new List<GroupMemberRelationShip>();
            GroupMemberRelationShip mySelft = new GroupMemberRelationShip()
            {
                Member = user,
                IsAccepted = true
            };
            memberGroupRelationShips.Add(mySelft);
            //duyệt danh sách id thành viên gửi lên từ form
            if (groupCreateForm.MembersId != null)
            {
                foreach (var memberId in groupCreateForm.MembersId!)
                {
                    var member = await _userService.GetUserByIdAsync(memberId)!;
                    //tạo ra 1 quan hệ thành viên có trạng thái là accepted
                    GroupMemberRelationShip memberGroupRelationShip = new GroupMemberRelationShip()
                    {
                        Member = member,
                        IsAccepted = true
                    };
                    //thêm vào list
                    memberGroupRelationShips.Add(memberGroupRelationShip);
                }
            }
            Group group = new Group()
            {
                LeaderId = user.Id?.ToString(),
                GroupName = groupCreateForm.GroupName,
                Members = memberGroupRelationShips,
                UrlAvatarGroup = groupCreateForm.UrlAvatarGroup?.FileName,
                UrlBackgroundGroup = groupCreateForm.UrlBackgroundGroup?.FileName,
                CreatedAt = DateTime.Now,
            };
            await _groupCollection.InsertOneAsync(group);
        }
        public async Task<bool> UpdateGroupServiceAsync(string groupId, GroupCreateForm groupCreateForm)
        {

            var filter = Builders<Group>.Filter.Eq(g => g.Id, groupId);
            var update = Builders<Group>.Update.Set(g => g.UpdatedAt, DateTime.Now);
            if (groupCreateForm?.UrlAvatarGroup != null)
            {
                update = update.Set(g => g.UrlAvatarGroup, groupCreateForm?.UrlAvatarGroup?.FileName);
            }
            if (groupCreateForm?.GroupName != null)
            {
                update = update.Set(g => g.GroupName, groupCreateForm?.GroupName);
            }
            if (groupCreateForm?.MembersId != null)
            {
                var isAddMembersToGroup = await AddMemberToGroupAsync(groupCreateForm?.MembersId!, groupId);
            }
            var result = await _groupCollection.UpdateOneAsync(filter, update);
            return result.ModifiedCount > 0;
        }
        public async Task<bool> AddMemberToGroupAsync(List<string> memberIds, string groupId)
        {
            List<GroupMemberRelationShip> memberGroupRelationShips = new List<GroupMemberRelationShip>();
            foreach (var memberId in memberIds)
            {
                var member = await _userService.GetUserByIdAsync(memberId)!;
                //tạo ra 1 quan hệ thành viên có trạng thái là accepted
                if (member != null)
                {
                    // Create a member-group relationship with the accepted status
                    GroupMemberRelationShip memberGroupRelationShip = new GroupMemberRelationShip()
                    {
                        Member = member,
                        IsAccepted = true
                    };
                    // Add to the list
                    memberGroupRelationShips.Add(memberGroupRelationShip);
                }
            }
            var filter = Builders<Group>.Filter.Eq(g => g.Id, groupId);
            var update = Builders<Group>.Update.PushEach(g => g.Members, memberGroupRelationShips);
            var result = await _groupCollection.UpdateOneAsync(filter, update);
            return result.ModifiedCount > 0;
        }
        public async Task RemoveGroupByIdAsync(string groupId)
        {
            // lấy ra group cần xóa
            Group group = await GetGroupById(groupId);
            User user = await _userService.GetUserByHttpContextUser();
            //lọc group
            var filter = Builders<Group>.Filter.Eq(x => x.Id, group.Id);
            if (user.Id == group.LeaderId)
            {
                await _groupCollection.DeleteOneAsync(filter);
            }
        }
        public async Task LeftGroupServiceAsync(string groupId)
        {
            // lấy ra group cần xóa
            User user = await _userService.GetUserByHttpContextUser();
            var memberId = user.Id;
            //lọc group
            var filter = Builders<Group>.Filter.And(
            Builders<Group>.Filter.Eq(g => g.Id, groupId),
            Builders<Group>.Filter.ElemMatch(g => g.Members, m => m.Member!.Id == memberId)
            );
            var update = Builders<Group>.Update.PullFilter(g => g.Members, m => m.Member!.Id == memberId);
            var result = await _groupCollection.UpdateOneAsync(filter, update); // cập nhật nhóm
        }
        public async Task<List<Group>?>? FindGroupByNameAsync(string inputStringNameGroup)
        {
            var groups = await GetGroupAll();
            // Lọc danh sách bạn bè dựa trên tên
            List<Group> groupJoinedBynames = groups.GroupJoined!.Where(group => group.GroupName != null && group.GroupName.IndexOf(inputStringNameGroup, StringComparison.OrdinalIgnoreCase) != -1).ToList();

            if(groupJoinedBynames.Count > 0 )
            {
                return groupJoinedBynames;
            }
            return null;
        }
    }
}
