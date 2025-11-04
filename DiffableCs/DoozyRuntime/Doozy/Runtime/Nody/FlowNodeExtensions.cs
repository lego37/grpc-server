namespace Doozy.Runtime.Nody;

[Extension]
public static class FlowNodeExtensions
{
	[CompilerGenerated]
	private sealed class <>c__3
	{
		public static readonly <>c__3<T> <>9; //Field offset: 0x0
		public static Func<FlowPort, Boolean> <>9__3_0; //Field offset: 0x0
		public static Func<FlowPort, Boolean> <>9__3_1; //Field offset: 0x0

		private static <>c__3`1() { }

		public <>c__3`1() { }

		internal bool <IsConnected>b__3_0(FlowPort p) { }

		internal bool <IsConnected>b__3_1(FlowPort p) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass0_0
	{
		public string portId; //Field offset: 0x0

		public <>c__DisplayClass0_0`1() { }

		internal bool <GetInputPortFromId>b__0(FlowPort port) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_0
	{
		public string portId; //Field offset: 0x0

		public <>c__DisplayClass1_0`1() { }

		internal bool <GetOutputPortFromId>b__0(FlowPort port) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		public string portId; //Field offset: 0x0

		public <>c__DisplayClass2_0`1() { }

		internal bool <GetPortFromId>b__0(FlowPort port) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_0
	{
		public string portId; //Field offset: 0x0

		public <>c__DisplayClass4_0`1() { }

		internal bool <IsConnectedToPort>b__0(FlowPort port) { }

		internal bool <IsConnectedToPort>b__1(FlowPort port) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass7_0
	{
		public T target; //Field offset: 0x0

		public <>c__DisplayClass7_0`1() { }

		internal void <SetFlowGraph>b__0(FlowPort port) { }

	}


	[Extension]
	public static bool CanDeletePort(T target, string portId) { }

	[Extension]
	public static bool DeletePort(T target, string portId) { }

	[Extension]
	public static FlowPort GetInputPortFromId(T target, string portId) { }

	[Extension]
	public static FlowPort GetOutputPortFromId(T target, string portId) { }

	[Extension]
	public static FlowPort GetPortFromId(T target, string portId) { }

	[Extension]
	public static bool IsConnected(T target) { }

	[Extension]
	public static bool IsConnectedToPort(T target, string portId) { }

	[Extension]
	public static T Ping(T target, FlowDirection flowDirection) { }

	[Extension]
	public static T RefreshNodeEditor(T target) { }

	[Extension]
	public static T RefreshNodeView(T target) { }

	[Extension]
	public static T SetFlowGraph(T target, FlowGraph flowGraph) { }

	[Extension]
	public static T SetNodeDescription(T target, string nodeDescription) { }

	[Extension]
	public static T SetNodeName(T target, string nodeName) { }

	[Extension]
	public static T SetPosition(T target, Vector2 position) { }

}

