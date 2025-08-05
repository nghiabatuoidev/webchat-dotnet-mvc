using JoyX.Models;

namespace JoyX.Forms
{
    public class GroupJoinRequestStatus
    {
        public List<Group>? GroupRequestJoin { get; set; }
        public List<Group>? GroupInvitationJoin { get; set; }
        public List<Group>? GroupJoined{ get; set; }
    }
}
