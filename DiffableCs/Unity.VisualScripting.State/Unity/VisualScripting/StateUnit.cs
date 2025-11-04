namespace Unity.VisualScripting;

[TypeIcon(typeof(StateGraph))]
[UnitCategory("Nesting")]
public sealed class StateUnit : NesterUnit<StateGraph, StateGraphAsset>
{
	[CompilerGenerated]
	private ControlInput <start>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private ControlInput <stop>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private ControlOutput <started>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private ControlOutput <stopped>k__BackingField; //Field offset: 0xB0

	[DoNotSerialize]
	public private ControlInput start
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	[DoNotSerialize]
	public private ControlOutput started
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	[DoNotSerialize]
	public private ControlInput stop
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	[DoNotSerialize]
	public private ControlOutput stopped
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public StateUnit() { }

	public StateUnit(StateGraphAsset macro) { }

	public virtual StateGraph DefaultGraph() { }

	protected virtual void Definition() { }

	[CompilerGenerated]
	public ControlInput get_start() { }

	[CompilerGenerated]
	public ControlOutput get_started() { }

	[CompilerGenerated]
	public ControlInput get_stop() { }

	[CompilerGenerated]
	public ControlOutput get_stopped() { }

	[CompilerGenerated]
	private void set_start(ControlInput value) { }

	[CompilerGenerated]
	private void set_started(ControlOutput value) { }

	[CompilerGenerated]
	private void set_stop(ControlInput value) { }

	[CompilerGenerated]
	private void set_stopped(ControlOutput value) { }

	private ControlOutput Start(Flow flow) { }

	private ControlOutput Stop(Flow flow) { }

	public static StateUnit WithStart() { }

}

