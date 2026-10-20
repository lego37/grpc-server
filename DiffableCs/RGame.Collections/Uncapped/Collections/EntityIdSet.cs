namespace Uncapped.Collections;

[DebuggerDisplay("Count = {Count}")]
[DebuggerTypeProxy(typeof(EntityIdSetDebugView))]
public class EntityIdSet : SparseSet
{
	public const int DefaultCapacity = 2048; //Field offset: 0x0
	public const int DefaultMaxEntityId = 2560; //Field offset: 0x0
	public const uint EntityIdMask = 1048575; //Field offset: 0x0
	private const uint EntityVersionMask = 4293918720; //Field offset: 0x0

	public EntityIdSet() { }

	public EntityIdSet(int capacity) { }

	public EntityIdSet(int capacity, int maxEntityId) { }

	public static uint CreateVersionedId(uint version, uint localId) { }

	public static uint GetMaskedId(uint entityId) { }

	public static uint GetVersionNum(uint entityId) { }

}

