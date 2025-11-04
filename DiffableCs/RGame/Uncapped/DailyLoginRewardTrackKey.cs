namespace Uncapped;

public struct DailyLoginRewardTrackKey : IEquatable<DailyLoginRewardTrackKey>
{
	private uint _trackId; //Field offset: 0x0

	public uint TrackId
	{
		 get { } //Length: 3
	}

	public DailyLoginRewardTrackKey(uint trackId) { }

	public DailyLoginRewardTrackKey(DailyLoginRewardTrackKey key) { }

	public virtual bool Equals(object obj) { }

	public uint get_TrackId() { }

	public virtual int GetHashCode() { }

	private override bool System.IEquatable<Uncapped.DailyLoginRewardTrackKey>.Equals(DailyLoginRewardTrackKey other) { }

}

