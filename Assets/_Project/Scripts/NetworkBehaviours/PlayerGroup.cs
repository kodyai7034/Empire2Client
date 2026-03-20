using Mirror;
using Empire2.Shared.Messages;
using UnityEngine;

namespace Empire2.NetworkBehaviours
{
    /// <summary>
    /// Thin NetworkBehaviour on Player prefab. Provides Commands for group actions.
    /// All logic delegates to GroupManager singleton.
    /// </summary>
    public class PlayerGroup : NetworkBehaviour
    {
        [Command]
        public void CmdInvite(uint targetNetId)
        {
            var mgr = GroupManager.Instance;
            if (mgr == null) return;

            string error = mgr.CreateInvite(netId, targetNetId);
            if (error != null)
            {
                connectionToClient.Send(new GroupActionResultMessage
                {
                    success = false,
                    message = error
                });
            }
        }

        [Command]
        public void CmdAcceptInvite()
        {
            var mgr = GroupManager.Instance;
            if (mgr == null) return;

            if (!mgr.AcceptInvite(netId))
            {
                connectionToClient.Send(new GroupActionResultMessage
                {
                    success = false,
                    message = "Invite expired or invalid."
                });
            }
        }

        [Command]
        public void CmdDeclineInvite()
        {
            var mgr = GroupManager.Instance;
            if (mgr == null) return;

            mgr.DeclineInvite(netId);
        }

        [Command]
        public void CmdLeaveGroup()
        {
            var mgr = GroupManager.Instance;
            if (mgr == null || !mgr.IsInGroup(netId)) return;

            mgr.RemoveMember(netId);
        }

        [Command]
        public void CmdKickMember(uint targetNetId)
        {
            var mgr = GroupManager.Instance;
            if (mgr == null) return;

            if (!mgr.IsLeader(netId))
            {
                connectionToClient.Send(new GroupActionResultMessage
                {
                    success = false,
                    message = "Only the group leader can kick."
                });
                return;
            }

            // Can't kick yourself
            if (targetNetId == netId) return;

            // Verify target is in same group
            var myGroup = mgr.GetGroup(netId);
            var targetGroup = mgr.GetGroup(targetNetId);
            if (myGroup == null || targetGroup == null || myGroup.GroupId != targetGroup.GroupId)
            {
                connectionToClient.Send(new GroupActionResultMessage
                {
                    success = false,
                    message = "Player is not in your group."
                });
                return;
            }

            mgr.RemoveMember(targetNetId);
        }

        [Command]
        public void CmdPromoteLeader(uint targetNetId)
        {
            var mgr = GroupManager.Instance;
            if (mgr == null) return;

            if (!mgr.IsLeader(netId))
            {
                connectionToClient.Send(new GroupActionResultMessage
                {
                    success = false,
                    message = "Only the group leader can promote."
                });
                return;
            }

            var myGroup = mgr.GetGroup(netId);
            if (myGroup == null) return;

            mgr.TransferLeadership(myGroup.GroupId, targetNetId);
        }

        [Command]
        public void CmdDisbandGroup()
        {
            var mgr = GroupManager.Instance;
            if (mgr == null) return;

            if (!mgr.IsLeader(netId))
            {
                connectionToClient.Send(new GroupActionResultMessage
                {
                    success = false,
                    message = "Only the group leader can disband."
                });
                return;
            }

            var myGroup = mgr.GetGroup(netId);
            if (myGroup == null) return;

            mgr.DisbandGroup(myGroup.GroupId);
        }
    }
}
