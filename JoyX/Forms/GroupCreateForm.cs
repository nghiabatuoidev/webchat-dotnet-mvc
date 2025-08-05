using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;

namespace JoyX.Forms
{
    public class GroupCreateForm
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }
        [BsonRepresentation(BsonType.ObjectId)]
        public List<string>? MembersId { get; set; } = null!;
        public string? GroupName { get; set; } = null;
        public IFormFile? UrlAvatarGroup { get; set; } = null!;
        public IFormFile? UrlBackgroundGroup { get; set; } = null!;
    }
}
