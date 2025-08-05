using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;

namespace JoyX.Models
{
    public class UserOrGroupChatViewModel
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }
        public string RoomId { get; set; }

        public string? Name { get; set; }
        public string? UrlAnhDaiDien { get; set; }
        public User? User { get; set; }
        public Group? Group { get; set; }


    }
}
