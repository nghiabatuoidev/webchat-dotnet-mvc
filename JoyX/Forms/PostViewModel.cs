using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;
using JoyX.Models;

namespace JoyX.Forms
{
    public class PostViewModel
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }
        [BsonRepresentation(BsonType.ObjectId)]
        public string? AuthorId { get; set; }
        public string? Title { get; set; }
        public IFormFileCollection? UrlImage { get; set; }
        public int? IsPublic { get; set; }
        public IFormFileCollection? UrlFile { get; set; }
        [BsonRepresentation(BsonType.ObjectId)]
        public List<string>? Tag { get; set;}
        public List<Comment>? Comment { get; set; }
        public List<Like>? Like { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? DeleteAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
