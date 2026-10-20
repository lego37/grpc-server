namespace Unity.VisualScripting;

[TypeIcon(typeof(IStateTransition))]
[UnitCategory("Nesting")]
[UnitShortTitle("Trigger Transition")]
[UnitSurtitle("State")]
public sealed class TriggerStateTransition : Unit
{
	[CompilerGenerated]
	private ControlInput <trigger>k__BackingField; //Field offset: 0x90

	[DoNotSerialize]
	[PortLabelHidden]
	public private ControlInput trigger
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public TriggerStateTransition() { }

	protected virtual void Definition() { }

	[CompilerGenerated]
	public ControlInput get_trigger() { }

	[CompilerGenerated]
	private void set_trigger(ControlInput value) { }

	private ControlOutput Trigger(Flow flow) { }

}

