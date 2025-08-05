using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace JoyX.Models
{
    public class FriendShip
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }
        [BsonRepresentation(BsonType.ObjectId)]
        public string? SenderId { get; set; }
        [BsonRepresentation(BsonType.ObjectId)]
        public List<string>? Users { get; set; }
        public List<User>? Followers { get; set; }
        public bool IsAccepted { get; set; } = false;
        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set;}

        public DateTime DeletedAt { get; set; }
    }
}
