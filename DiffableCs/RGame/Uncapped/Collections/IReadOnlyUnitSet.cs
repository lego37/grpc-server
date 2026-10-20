namespace Uncapped.Collections;

[DefaultMember("Item")]
public interface IReadOnlyUnitSet : IReadOnlySet<Unit>, IReadOnlyCollection<Unit>, IEnumerable<Unit>, IEnumerable, IReadOnlyList<Unit>
{

	public ReadOnlySpan<Unit> AsSpan
	{
		 get { } //Length: 0
	}

	public ReadOnlySpan<UInt32> EntityIds
	{
		 get { } //Length: 0
	}

	public IReadOnlySet<UInt32> EntitySet
	{
		 get { } //Length: 0
	}

	public Unit Item
	{
		 get { } //Length: 0
	}

	public bool Contains(uint entityId) { }

	public ReadOnlySpan<Unit> get_AsSpan() { }

	public ReadOnlySpan<UInt32> get_EntityIds() { }

	public IReadOnlySet<UInt32> get_EntitySet() { }

	public Unit get_Item(uint entityId) { }

	public Enumerator GetEnumerator() { }

	public bool TryGet(uint entityId, out Unit unit) { }

}

