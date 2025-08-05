using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;
using JoyX.Models;

namespace JoyX.Forms
{
    public class GroupMemberRelationShip
    {
       
        public User? Member { get; set; }
        // có được chấp nhận là thành viên nhóm không
        public bool? IsAccepted { get; set; } = false!;
        // có rời nhóm hay chưa
        public bool? IsLeft { get; set; } = false!;
        // có lời mời tham gia nhóm không
        public bool? IsInvitationJoin { get; set; } = false;

    }
}
