using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;
using JoyX.Forms;

namespace JoyX.Models
{
    public class Reels
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }
        public User? User { get; set; } = null!;
        public string? Image { get; set; } = null!;
        public List<string>? ViewerIds { get; set; } = new List<string>();
        public DateTime? ExpirationTime { get; set; }
        public DateTime? CreatedAt { get; set; } = null!;

        public DateTime? UpdateAt { get; set; } = null!;

        public DateTime? DeletedAt { get; set; } = null!;
    }
}
