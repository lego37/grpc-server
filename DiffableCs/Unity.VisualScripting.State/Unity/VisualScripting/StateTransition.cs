namespace Unity.VisualScripting;

public abstract class StateTransition : GraphElement<StateGraph>, IStateTransition, IGraphElementWithDebugData, IGraphElement, IGraphItem, INotifiedCollectionItem, IDisposable, IPrewarmable, IAotStubbable, IIdentifiable, IAnalyticsIdentifiable, IConnection<IState, IState>
{
	internal class DebugData : IStateTransitionDebugData, IGraphElementDebugData
	{
		[CompilerGenerated]
		private Exception <runtimeException>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private int <lastBranchFrame>k__BackingField; //Field offset: 0x18
		[CompilerGenerated]
		private float <lastBranchTime>k__BackingField; //Field offset: 0x1C

		public override int lastBranchFrame
		{
			[CompilerGenerated]
			 get { } //Length: 4
			[CompilerGenerated]
			 set { } //Length: 4
		}

		public override float lastBranchTime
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
		public override int get_lastBranchFrame() { }

		[CompilerGenerated]
		public override float get_lastBranchTime() { }

		[CompilerGenerated]
		public override Exception get_runtimeException() { }

		[CompilerGenerated]
		public void set_lastBranchFrame(int value) { }

		[CompilerGenerated]
		public void set_lastBranchTime(float value) { }

		[CompilerGenerated]
		public override void set_runtimeException(Exception value) { }

	}

	[CompilerGenerated]
	private IState <source>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private IState <destination>k__BackingField; //Field offset: 0x30

	public virtual int dependencyOrder
	{
		 get { } //Length: 6
	}

	[Serialize]
	public internal override IState destination
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 82
	}

	[Serialize]
	public internal override IState source
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 82
	}

	protected StateTransition() { }

	protected StateTransition(IState source, IState destination) { }

	public override void Branch(Flow flow) { }

	public override IGraphElementDebugData CreateDebugData() { }

	public virtual int get_dependencyOrder() { }

	[CompilerGenerated]
	public override IState get_destination() { }

	[CompilerGenerated]
	public override IState get_source() { }

	public virtual AnalyticsIdentifier GetAnalyticsIdentifier() { }

	public virtual void Instantiate(GraphReference instance) { }

	public abstract void OnEnter(Flow flow) { }

	public abstract void OnExit(Flow flow) { }

	[CompilerGenerated]
	internal void set_destination(IState value) { }

	[CompilerGenerated]
	internal void set_source(IState value) { }

	public virtual void Uninstantiate(GraphReference instance) { }

}

