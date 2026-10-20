namespace Uncapped.Collections.ComponentBuffers;

internal sealed class ComponentArrayBufferDebugView
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c<T> <>9; //Field offset: 0x0
		public static Func<UInt32, UInt32> <>9__5_0; //Field offset: 0x0
		public static Func<UInt32, UInt32> <>9__5_1; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal uint <get_Detail_View>b__5_0(uint id) { }

		internal uint <get_Detail_View>b__5_1(uint id) { }

	}

	private readonly ComponentArrayBuffer<T> _componentArrayBuffer; //Field offset: 0x0

	[DebuggerBrowsable(DebuggerBrowsableState::Collapsed (2))]
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"entityId", "components"}])]
	public ValueTuple<String, T[]>[] Detail_View
	{
		 get { } //Length: 3614
	}

	[DebuggerBrowsable(DebuggerBrowsableState::Collapsed (2))]
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"entityId", "components"}])]
	public ValueTuple<UInt32, T[]>[] Simple_View
	{
		 get { } //Length: 531
	}

	public ComponentArrayBufferDebugView`1(ComponentArrayBuffer<T> componentArrayBuffer) { }

	public ValueTuple<String, T[]>[] get_Detail_View() { }

	public ValueTuple<UInt32, T[]>[] get_Simple_View() { }

}

