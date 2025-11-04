namespace Uncapped.Collections.ComponentBuffers;

[DebuggerDisplay("Count = {Count}")]
[DebuggerTypeProxy(typeof(ComponentBufferDebugView`1))]
public class NativeComponentBuffer : NativeSparseDataSet<T>
{

	private NativeComponentBuffer`1(NativeEntityIdSet ids) { }

	private NativeComponentBuffer`1(NativeEntityIdSet ids, NativeArray<T> valuesArray) { }

	public static NativeComponentBuffer<T> CreateMutable() { }

	public static NativeComponentBuffer<T> CreateReadOnly() { }

}

