namespace Uncapped.Collections.ComponentBuffers;

internal sealed class ComponentBufferDebugView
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

	private readonly IReadOnlySparseDataSet_Common<T> _componentBuffer; //Field offset: 0x0

	[DebuggerBrowsable(DebuggerBrowsableState::Collapsed (2))]
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"entityId", "component"}])]
	public ValueTuple<String, T>[] Detail_View
	{
		 get { } //Length: 4290
	}

	[DebuggerBrowsable(DebuggerBrowsableState::Collapsed (2))]
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"entityId", "component"}])]
	public ValueTuple<UInt32, T>[] Simple_View
	{
		 get { } //Length: 25
	}

	public ComponentBufferDebugView`1(IReadOnlySparseDataSet_Common<T> componentBuffer) { }

	public ValueTuple<String, T>[] get_Detail_View() { }

	public ValueTuple<UInt32, T>[] get_Simple_View() { }

}

