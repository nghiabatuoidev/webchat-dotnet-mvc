using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;
using JoyX.Models;

namespace JoyX.Forms
{
    public class ConversationInfoViewModel
    {
        [BsonRepresentation(BsonType.ObjectId)]
        public string? ReceiverId { get; set; }
        [BsonRepresentation(BsonType.ObjectId)]
        public string? ConversationId { get; set; }
        public string? UrlAvatar { get; set; }
        public string? Name { get; set; }
        public Message? NewMessage { get; set; }
        public string? Role { get; set; }
        public string? Type { get; set; }
    }
}
