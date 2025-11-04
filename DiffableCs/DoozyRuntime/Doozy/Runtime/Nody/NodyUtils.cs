namespace Doozy.Runtime.Nody;

public static class NodyUtils
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		public FlowNode n2; //Field offset: 0x10
		public FlowNode n1; //Field offset: 0x18

		public <>c__DisplayClass2_0() { }

		internal bool <IsNodeConnectedToNode>b__0(FlowPort port) { }

		internal bool <IsNodeConnectedToNode>b__1(FlowPort port) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_0
	{
		public FlowPort port; //Field offset: 0x10
		public FlowGraph graph; //Field offset: 0x18

		public <>c__DisplayClass4_0() { }

		internal void <DisconnectPort>b__0(FlowPort p) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass6_0
	{
		public FlowPort port; //Field offset: 0x10

		public <>c__DisplayClass6_0() { }

		internal void <DisconnectPortFromNode>b__0(FlowPort nodePort) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass7_0
	{
		public FlowGraph graph; //Field offset: 0x10

		public <>c__DisplayClass7_0() { }

		internal void <DisconnectNode>b__0(FlowPort port) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass8_0
	{
		public FlowNode n2; //Field offset: 0x10
		public FlowNode n1; //Field offset: 0x18

		public <>c__DisplayClass8_0() { }

		internal void <DisconnectNodeFromNode>b__0(FlowPort port) { }

		internal void <DisconnectNodeFromNode>b__1(FlowPort port) { }

	}


	public static bool CanConnect(FlowPort p1, FlowPort p2) { }

	public static bool DisconnectNode(FlowNode node, FlowGraph graph) { }

	public static bool DisconnectNodeFromNode(FlowNode n1, FlowNode n2) { }

	public static bool DisconnectPort(FlowPort port, FlowGraph graph) { }

	public static bool DisconnectPortFromNode(FlowPort port, FlowNode node) { }

	public static bool DisconnectPortFromPort(FlowPort p1, FlowPort p2) { }

	public static bool IsGoingBackwards(FlowNode currentNode, FlowNode previousNode) { }

	public static bool IsNodeConnectedToNode(FlowNode n1, FlowNode n2) { }

	public static bool IsPortConnectedToNode(FlowPort port, FlowNode node) { }

}

