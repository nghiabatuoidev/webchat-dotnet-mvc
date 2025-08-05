using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;
using JoyX.Forms;

namespace JoyX.Models
{
    public class Room
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }
        public List<User>? Members { get; set; } = null;
        public List<GroupMemberRelationShip>? MemberGroups { get; set; } = null;
        public Group? group { get; set; }
        public DateTime? CreatedAt { get; set; } = null;
        public DateTime? DeletedAt { get; set; } = null;

    }
}
