namespace Uncapped.Collections;

[DebuggerDisplay("Count = {Count}")]
[DebuggerTypeProxy(typeof(EntityIdSetDebugView))]
public class NativeEntityIdSet : NativeSparseSet
{

	public NativeEntityIdSet() { }

	public NativeEntityIdSet(int capacity) { }

	public NativeEntityIdSet(int capacity, int maxEntityId) { }

}

