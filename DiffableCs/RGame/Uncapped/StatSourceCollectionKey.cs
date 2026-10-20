namespace Uncapped;

public struct StatSourceCollectionKey : IEquatable<StatSourceCollectionKey>
{
	private ProgressionSourceType _sourceType; //Field offset: 0x0
	private ProgressionKey _progressionKey; //Field offset: 0x4

	public ProgressionKey ProgressionKey
	{
		 get { } //Length: 5
	}

	public ProgressionSourceType SourceType
	{
		 get { } //Length: 3
	}

	public StatSourceCollectionKey(ProgressionSourceType sourceType, ProgressionKey key) { }

	public StatSourceCollectionKey(ProgressionSourceType sourceType, ProgressionKey key) { }

	public virtual bool Equals(object obj) { }

	public ProgressionKey get_ProgressionKey() { }

	public ProgressionSourceType get_SourceType() { }

	public virtual int GetHashCode() { }

	private override bool System.IEquatable<Uncapped.StatSourceCollectionKey>.Equals(StatSourceCollectionKey other) { }

}

