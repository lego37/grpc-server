namespace Uncapped;

public struct ProgressionKey : IEquatable<ProgressionKey>
{
	private uint _seasonId; //Field offset: 0x0
	private uint _progressionId; //Field offset: 0x4

	public uint ProgressionId
	{
		 get { } //Length: 4
	}

	public uint SeasonId
	{
		 get { } //Length: 3
	}

	public ProgressionKey(uint seasonId, uint progressionId) { }

	public ProgressionKey(ProgressionKey key) { }

	public virtual bool Equals(object obj) { }

	public uint get_ProgressionId() { }

	public uint get_SeasonId() { }

	public virtual int GetHashCode() { }

	private override bool System.IEquatable<Uncapped.ProgressionKey>.Equals(ProgressionKey other) { }

}

