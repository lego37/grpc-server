namespace Steamworks.Data;

public struct ConnectionLaneStatus
{
	internal int cbPendingUnreliable; //Field offset: 0x0
	internal int cbPendingReliable; //Field offset: 0x4
	internal int cbSentUnackedReliable; //Field offset: 0x8
	internal int _reservePad1; //Field offset: 0xC
	internal long ecQueueTime; //Field offset: 0x10
	internal UInt32[] reserved; //Field offset: 0x18

	public int PendingReliable
	{
		 get { } //Length: 4
	}

	public int PendingUnreliable
	{
		 get { } //Length: 3
	}

	public int SentUnackedReliable
	{
		 get { } //Length: 4
	}

	public int get_PendingReliable() { }

	public int get_PendingUnreliable() { }

	public int get_SentUnackedReliable() { }

}

