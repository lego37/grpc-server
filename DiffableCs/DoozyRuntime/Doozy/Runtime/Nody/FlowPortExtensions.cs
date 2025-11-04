namespace Doozy.Runtime.Nody;

[Extension]
public static class FlowPortExtensions
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_0
	{
		public string otherPortId; //Field offset: 0x0

		public <>c__DisplayClass1_0`1() { }

		internal bool <IsConnectedToPort>b__0(string c) { }

		internal bool <IsConnectedToPort>b__1(string c) { }

	}


	[Extension]
	public static bool IsConnectedToPort(T target, string otherPortId) { }

	[Extension]
	public static T Ping(T target, FlowDirection flowDirection) { }

	[Extension]
	public static T RefreshPortEditor(T target) { }

	[Extension]
	public static T RefreshPortView(T target) { }

	[Extension]
	public static T RemoveConnection(T target, string portId) { }

	[Extension]
	public static T SetCanBeDeleted(T target, bool canBeDeleted) { }

	[Extension]
	public static T SetCanBeReordered(T target, bool canBeReordered) { }

	[Extension]
	public static T SetCapacity(T target, PortCapacity capacity) { }

	[Extension]
	public static T SetDirection(T target, PortDirection direction) { }

	[Extension]
	public static T SetNodeId(T target, string nodeId) { }

}

