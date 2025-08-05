using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;
using JoyX.Forms;

namespace JoyX.Models
{
    public class Comment
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }
        public User? User { get; set; } = null!;
        public string? Content { get; set; } = null!;
        public List<ReplyComment> ReplyComments { get; set; } = new List<ReplyComment>();
        public DateTime? CreatedAt { get; set; } = null!;

        public DateTime? UpdateAt { get; set; } = null!;

        public DateTime? DeletedAt { get; set; } = null!;
    }
}
