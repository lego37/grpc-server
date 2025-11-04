namespace Unity.VisualScripting;

[DisplayName("Script State")]
[SerializationVersion("A", new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {}])]
[TypeIcon(typeof(FlowGraph))]
public sealed class FlowState : NesterState<FlowGraph, ScriptGraphAsset>, IGraphEventListener
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<EventHook, Boolean> <>9__2_0; //Field offset: 0x8
		public static Func<IGraphParentElement, Boolean> <>9__2_1; //Field offset: 0x10
		public static Func<EventHook, Boolean> <>9__3_0; //Field offset: 0x18
		public static Func<IGraphParentElement, Boolean> <>9__3_1; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		internal bool <OnEnterImplementation>b__2_0(EventHook hook) { }

		internal bool <OnEnterImplementation>b__2_1(IGraphParentElement parent) { }

		internal bool <OnExitImplementation>b__3_0(EventHook hook) { }

		internal bool <OnExitImplementation>b__3_1(IGraphParentElement parent) { }

	}


	public FlowState() { }

	public FlowState(ScriptGraphAsset macro) { }

	public virtual FlowGraph DefaultGraph() { }

	public static FlowGraph GraphWithEnterUpdateExit() { }

	public override bool IsListening(GraphPointer pointer) { }

	protected virtual void OnEnterImplementation(Flow flow) { }

	protected virtual void OnExitImplementation(Flow flow) { }

	public override void StartListening(GraphStack stack) { }

	public override void StopListening(GraphStack stack) { }

	public static FlowState WithEnterUpdateExit() { }

}

