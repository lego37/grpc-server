namespace Uncapped;

public class DebugInfoUpdate
{
	public List<GameConnectionInfo> GameInstanceList; //Field offset: 0x10
	public List<PlayerHandle> OnlinePlayers; //Field offset: 0x18
	public List<MatchmakingQueueInfo> QueueStates; //Field offset: 0x20
	public int NumberConnectedClients; //Field offset: 0x28
	public DateTime ServerTimeTravel; //Field offset: 0x30

	public DebugInfoUpdate() { }

	public void Clear() { }

	public void Update(DebugInfoUpdateNotification update) { }

}

