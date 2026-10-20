namespace Unity.Collections;

internal sealed class NativeHashSetDebuggerTypeProxy
{
	private HashMapHelper<T>* Data; //Field offset: 0x0

	public List<T> Items
	{
		 get { } //Length: 522
	}

	public NativeHashSetDebuggerTypeProxy`1(NativeHashSet<T> data) { }

	public List<T> get_Items() { }

}

