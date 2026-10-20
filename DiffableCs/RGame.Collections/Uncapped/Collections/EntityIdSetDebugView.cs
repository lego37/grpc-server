namespace Uncapped.Collections;

internal sealed class EntityIdSetDebugView
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<UInt32, UInt32> <>9__5_0; //Field offset: 0x8
		public static Func<UInt32, UInt32> <>9__5_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal uint <get_Detail_View>b__5_0(uint id) { }

		internal uint <get_Detail_View>b__5_1(uint id) { }

	}

	private IReadOnlySparseSet _sparseSet; //Field offset: 0x10

	[DebuggerBrowsable(DebuggerBrowsableState::Collapsed (2))]
	public String[] Detail_View
	{
		 get { } //Length: 3471
	}

	[DebuggerBrowsable(DebuggerBrowsableState::Collapsed (2))]
	public UInt32[] Simple_View
	{
		 get { } //Length: 528
	}

	public EntityIdSetDebugView(SparseSet sparseSet) { }

	public String[] get_Detail_View() { }

	public UInt32[] get_Simple_View() { }

}

