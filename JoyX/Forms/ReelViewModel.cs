using JoyX.Models;
using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;

namespace JoyX.Forms
{
    public class ReelViewModel
    {
        public User? User { get; set; } = null!;
        public IFormFile? Image { get; set; } = null!;
        public DateTime? CreatedAt { get; set; } = null!;

        public DateTime? UpdateAt { get; set; } = null!;

        public DateTime? DeletedAt { get; set; } = null!;
    }
}
