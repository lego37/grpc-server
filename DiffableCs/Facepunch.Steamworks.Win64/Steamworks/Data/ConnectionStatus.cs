namespace Steamworks.Data;

public struct ConnectionStatus
{
	internal ConnectionState state; //Field offset: 0x0
	internal int ping; //Field offset: 0x4
	internal float connectionQualityLocal; //Field offset: 0x8
	internal float connectionQualityRemote; //Field offset: 0xC
	internal float outPacketsPerSec; //Field offset: 0x10
	internal float outBytesPerSec; //Field offset: 0x14
	internal float inPacketsPerSec; //Field offset: 0x18
	internal float inBytesPerSec; //Field offset: 0x1C
	internal int sendRateBytesPerSecond; //Field offset: 0x20
	internal int cbPendingUnreliable; //Field offset: 0x24
	internal int cbPendingReliable; //Field offset: 0x28
	internal int cbSentUnackedReliable; //Field offset: 0x2C
	internal long ecQueueTime; //Field offset: 0x30
	internal UInt32[] reserved; //Field offset: 0x38

	public float ConnectionQualityLocal
	{
		 get { } //Length: 6
	}

	public float ConnectionQualityRemote
	{
		 get { } //Length: 6
	}

	public float InBytesPerSec
	{
		 get { } //Length: 6
	}

	public float InPacketsPerSec
	{
		 get { } //Length: 6
	}

	public float OutBytesPerSec
	{
		 get { } //Length: 6
	}

	public float OutPacketsPerSec
	{
		 get { } //Length: 6
	}

	public int PendingReliable
	{
		 get { } //Length: 4
	}

	public int PendingUnreliable
	{
		 get { } //Length: 4
	}

	public int Ping
	{
		 get { } //Length: 4
	}

	public int SentUnackedReliable
	{
		 get { } //Length: 4
	}

	public float get_ConnectionQualityLocal() { }

	public float get_ConnectionQualityRemote() { }

	public float get_InBytesPerSec() { }

	public float get_InPacketsPerSec() { }

	public float get_OutBytesPerSec() { }

	public float get_OutPacketsPerSec() { }

	public int get_PendingReliable() { }

	public int get_PendingUnreliable() { }

	public int get_Ping() { }

	public int get_SentUnackedReliable() { }

}

