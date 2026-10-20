namespace Unity.VisualScripting;

[SerializationVersion("A", new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {}])]
public sealed class StateGraph : Graph, IGraphEventListener
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<IState, Boolean> <>9__22_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <Start>b__22_0(IState s) { }

	}

	[CompilerGenerated]
	private GraphElementCollection<IState> <states>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private GraphConnectionCollection<IStateTransition, IState, IState> <transitions>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private GraphElementCollection<GraphGroup> <groups>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private GraphElementCollection<StickyNote> <sticky>k__BackingField; //Field offset: 0x58

	[DoNotSerialize]
	public internal GraphElementCollection<GraphGroup> groups
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 82
	}

	[DoNotSerialize]
	public internal GraphElementCollection<IState> states
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 82
	}

	[DoNotSerialize]
	public private GraphElementCollection<StickyNote> sticky
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	[DoNotSerialize]
	public internal GraphConnectionCollection<IStateTransition, IState, IState> transitions
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 82
	}

	public StateGraph() { }

	public virtual IGraphData CreateData() { }

	[CompilerGenerated]
	public GraphElementCollection<GraphGroup> get_groups() { }

	[CompilerGenerated]
	public GraphElementCollection<IState> get_states() { }

	[CompilerGenerated]
	public GraphElementCollection<StickyNote> get_sticky() { }

	[CompilerGenerated]
	public GraphConnectionCollection<IStateTransition, IState, IState> get_transitions() { }

	private HashSet<IState> GetActiveStatesNoAlloc(GraphPointer pointer) { }

	public override bool IsListening(GraphPointer pointer) { }

	[CompilerGenerated]
	internal void set_groups(GraphElementCollection<GraphGroup> value) { }

	[CompilerGenerated]
	internal void set_states(GraphElementCollection<IState> value) { }

	[CompilerGenerated]
	private void set_sticky(GraphElementCollection<StickyNote> value) { }

	[CompilerGenerated]
	internal void set_transitions(GraphConnectionCollection<IStateTransition, IState, IState> value) { }

	public void Start(Flow flow) { }

	public override void StartListening(GraphStack stack) { }

	public void Stop(Flow flow) { }

	public override void StopListening(GraphStack stack) { }

	public static StateGraph WithStart() { }

}

