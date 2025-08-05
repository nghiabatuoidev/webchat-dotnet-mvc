using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;

namespace JoyX.Models
{
    public class Like
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }
        [BsonRepresentation(BsonType.ObjectId)]
        public string? PostId {get;set;}
        [BsonRepresentation(BsonType.ObjectId)]
        public string? UserId { get; set; }
        public bool? IsLike { get; set; } = false;
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdateAt { get; set; }
        public DateTime? DeletedAt { get; set; }
    }
}
