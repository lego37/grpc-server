namespace Uncapped;

public abstract class EventKey : IEquatable<EventKey>
{
	protected Nullable<Int32> _manualKey; //Field offset: 0x10

	protected EventKey() { }

	public virtual bool Equals(object obj) { }

	private bool EqualsImpl(EventKey other) { }

	public virtual int GetHashCode() { }

	public override void InitKey(ref int level) { }

	private override bool System.IEquatable<Uncapped.EventKey>.Equals(EventKey other) { }

}

