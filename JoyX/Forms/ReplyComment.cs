using JoyX.Models;
using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;

namespace JoyX.Forms
{
    public class ReplyComment
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }
        public ReplyComment? Comment { get; set; }

        public User? User { get; set; } = null!;
        public string? Content { get; set; } = null!;
        public DateTime? CreatedAt { get; set; } = null!;

        public DateTime? UpdateAt { get; set; } = null!;

        public DateTime? DeletedAt { get; set; } = null!;
    }
}
