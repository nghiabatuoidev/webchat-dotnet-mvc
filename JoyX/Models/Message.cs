using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;

namespace JoyX.Models
{
    public class Message
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }
        public User? Sender { get; set; } = null!;
        [BsonRepresentation(BsonType.ObjectId)]
        public string? ConversationId { get; set; } = null!;
        public string? Content { get; set; } = null;
        public string? UrlImgMessage { get; set; } = null!;
        [BsonRepresentation(BsonType.ObjectId)]
        public List<string>? ViewerIds { get; set; } = new List<string>();
        public List<string>? UserDeleted { get; set; } = new List<string>();
        public bool? IsDeleted { get; set; }
        public DateTime? Timestamp { get; set; } = null!;
        public DateTime? DeletedAt { get; set; } = null!;
    }
}
