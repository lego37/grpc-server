namespace Uncapped;

public enum MatchmakingStatus
{
	None = 0,
	WaitingForInviteResponse = 1,
	ReceivedInvite = 2,
	WaitingToQueuePartyLeader = 3,
	WaitingToQueuePartyMember = 4,
	InQueue = 5,
	LeavingQueue = 6,
	MatchFound = 7,
	Error = 8,
	ReceivedInvite1v1ChallengeGame = 9,
	InQueuePendingInvite1v1ChallengeGame = 10,
	InCustomLobby = 11,
	ReceivedInviteCustomLobby = 12,
	InQueueReceivedInviteCustomLobby = 13,
	ReceivedInvite2vAI = 14,
	InQueueReceivedInvite2vAI = 15,
	WaitingToRequeuePartyLeader = 16,
}

