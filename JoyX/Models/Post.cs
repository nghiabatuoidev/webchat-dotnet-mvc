using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;

namespace JoyX.Models
{
    public class Post
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }
        [BsonRepresentation(BsonType.ObjectId)]
        public string? AuthorId { get; set; }
        public string? Title { get; set; }
        public List<string>? UrlImage { get; set; }
        public int? IsPublic { get; set; }
        public List<string>? UrlFile { get; set; }
        public List<string>? Tag { get; set;}
        public List<Comment>? Comments { get; set; } = new List<Comment>();
        //public List<string>? Likes { get; set; } = new List<string>();
        public List<Like>? Likes { get; set; } = new List<Like>();
        [BsonRepresentation(BsonType.ObjectId)]
        public List<string>? ViewerIds { get; set; } = new List<string>()!;
        public DateTime? CreatedAt { get; set; }
        public DateTime? DeleteAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
