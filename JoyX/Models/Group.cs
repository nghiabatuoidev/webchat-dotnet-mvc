using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;
using JoyX.Forms;

namespace JoyX.Models
{
    public class Group
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }
        [BsonRepresentation(BsonType.ObjectId)]
        public string? LeaderId { get; set; } = null!;
        public List<GroupMemberRelationShip>? Members { get; set; } = null!;
        public string? GroupName { get; set; } = null;
        public string? UrlAvatarGroup { get; set; } = null!;
        public string? UrlBackgroundGroup { get; set; } = null!;
        public bool? IsRemove { get; set; } = false;

        public DateTime? CreatedAt { get; set; } = null!;

        public DateTime? UpdatedAt { get; set; } = null!;

        public DateTime? DeletedAt { get; set; } = null!;
    }
}
