namespace Unity.VisualScripting;

public abstract class State : GraphElement<StateGraph>, IState, IGraphElementWithDebugData, IGraphElement, IGraphItem, INotifiedCollectionItem, IDisposable, IPrewarmable, IAotStubbable, IIdentifiable, IAnalyticsIdentifiable, IGraphElementWithData
{
	internal class Data : IGraphElementData
	{
		public bool isActive; //Field offset: 0x10
		public bool hasEntered; //Field offset: 0x11

		public Data() { }

	}

	internal class DebugData : IStateDebugData, IGraphElementDebugData
	{
		[CompilerGenerated]
		private int <lastEnterFrame>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private float <lastExitTime>k__BackingField; //Field offset: 0x14
		[CompilerGenerated]
		private Exception <runtimeException>k__BackingField; //Field offset: 0x18

		public override int lastEnterFrame
		{
			[CompilerGenerated]
			 get { } //Length: 112
			[CompilerGenerated]
			 set { } //Length: 876
		}

		public override float lastExitTime
		{
			[CompilerGenerated]
			 get { } //Length: 6
			[CompilerGenerated]
			 set { } //Length: 6
		}

		public override Exception runtimeException
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 82
		}

		public DebugData() { }

		[CompilerGenerated]
		public override int get_lastEnterFrame() { }

		[CompilerGenerated]
		public override float get_lastExitTime() { }

		[CompilerGenerated]
		public override Exception get_runtimeException() { }

		[CompilerGenerated]
		public void set_lastEnterFrame(int value) { }

		[CompilerGenerated]
		public void set_lastExitTime(float value) { }

		[CompilerGenerated]
		public override void set_runtimeException(Exception value) { }

	}

	public const float DefaultWidth = 170; //Field offset: 0x0
	[CompilerGenerated]
	private bool <isStart>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private Vector2 <position>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	private float <width>k__BackingField; //Field offset: 0x34

	[DoNotSerialize]
	public override bool canBeDestination
	{
		 get { } //Length: 3
	}

	[DoNotSerialize]
	public override bool canBeSource
	{
		 get { } //Length: 3
	}

	public override IEnumerable<IStateTransition> incomingTransitions
	{
		 get { } //Length: 142
	}

	[Serialize]
	public override bool isStart
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public override IEnumerable<IStateTransition> outgoingTransitions
	{
		 get { } //Length: 160
	}

	protected List<IStateTransition> outgoingTransitionsNoAlloc
	{
		 get { } //Length: 167
	}

	[Serialize]
	public override Vector2 position
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public override IEnumerable<IStateTransition> transitions
	{
		 get { } //Length: 515
	}

	[Serialize]
	public override float width
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		 set { } //Length: 6
	}

	protected State() { }

	public virtual void BeforeRemove() { }

	protected void CopyFrom(State source) { }

	public override IGraphElementData CreateData() { }

	public override IGraphElementDebugData CreateDebugData() { }

	public void Disconnect() { }

	protected override void FixedUpdateImplementation(Flow flow) { }

	public override bool get_canBeDestination() { }

	public override bool get_canBeSource() { }

	public override IEnumerable<IStateTransition> get_incomingTransitions() { }

	[CompilerGenerated]
	public override bool get_isStart() { }

	public override IEnumerable<IStateTransition> get_outgoingTransitions() { }

	protected List<IStateTransition> get_outgoingTransitionsNoAlloc() { }

	[CompilerGenerated]
	public override Vector2 get_position() { }

	public override IEnumerable<IStateTransition> get_transitions() { }

	[CompilerGenerated]
	public override float get_width() { }

	public virtual AnalyticsIdentifier GetAnalyticsIdentifier() { }

	public virtual void Instantiate(GraphReference instance) { }

	protected override void LateUpdateImplementation(Flow flow) { }

	public override void OnBranchTo(Flow flow, IState destination) { }

	public override void OnEnter(Flow flow, StateEnterReason reason) { }

	protected override void OnEnterImplementation(Flow flow) { }

	public override void OnExit(Flow flow, StateExitReason reason) { }

	protected override void OnExitImplementation(Flow flow) { }

	[CompilerGenerated]
	public override void set_isStart(bool value) { }

	[CompilerGenerated]
	public override void set_position(Vector2 value) { }

	[CompilerGenerated]
	public override void set_width(float value) { }

	public virtual void Uninstantiate(GraphReference instance) { }

	private override StateGraph Unity.VisualScripting.IState.get_graph() { }

	protected override void UpdateImplementation(Flow flow) { }

}

