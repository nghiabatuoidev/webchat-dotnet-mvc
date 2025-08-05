using Microsoft.Extensions.Logging.Abstractions;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System.ComponentModel.DataAnnotations;

namespace JoyX.Models
{
    public class User
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Email { get; set; }
       
        public string? Password { get; set; }
        public string? HoTen { get; set; }
        public string? Role { get; set; }
        public string? UrlAnhDaiDien { get; set; }
        public string? UrlAnhBia { get; set; }
        public string? UrlAnhNoiBat { get; set; }
        public string? Description { get; set; }
        public string? GioiTinh { get; set; }
        public string? Work { get; set; }
        public string? Address { get; set; }
        public string? Relationship { get; set; }
        public DateOnly? NgaySinh { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? DeletedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public bool? IsDeledAt { get; set; }
        public bool? IsBlock { get; set; }
        public string? ConnectId { get; set; }
    }
}
