namespace Unity.VisualScripting;

[SerializationVersion("A", new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {}])]
public sealed class FlowStateTransition : NesterStateTransition<FlowGraph, ScriptGraphAsset>, IGraphEventListener
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<EventHook, Boolean> <>9__4_0; //Field offset: 0x8
		public static Func<IGraphParentElement, Boolean> <>9__4_1; //Field offset: 0x10
		public static Func<EventHook, Boolean> <>9__5_0; //Field offset: 0x18
		public static Func<IGraphParentElement, Boolean> <>9__5_1; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		internal bool <OnEnter>b__4_0(EventHook hook) { }

		internal bool <OnEnter>b__4_1(IGraphParentElement parent) { }

		internal bool <OnExit>b__5_0(EventHook hook) { }

		internal bool <OnExit>b__5_1(IGraphParentElement parent) { }

	}


	public FlowStateTransition() { }

	public FlowStateTransition(IState source, IState destination) { }

	public virtual FlowGraph DefaultGraph() { }

	public static FlowGraph GraphWithDefaultTrigger() { }

	public override bool IsListening(GraphPointer pointer) { }

	public virtual void OnEnter(Flow flow) { }

	public virtual void OnExit(Flow flow) { }

	public override void StartListening(GraphStack stack) { }

	public override void StopListening(GraphStack stack) { }

	public static FlowStateTransition WithDefaultTrigger(IState source, IState destination) { }

}

