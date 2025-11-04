namespace Uncapped.ObjectiveFramework;

[TypeIcon(typeof(CustomEvent))]
[UnitCategory("RGame")]
public class ConditionCheck : Unit
{
	public ValueInput ObjectiveDefinition; //Field offset: 0x90
	[CompilerGenerated]
	private ValueInput <DefaultBehavior>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private ValueOutput <Result>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private ControlInput <Enter>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private ControlOutput <Exit>k__BackingField; //Field offset: 0xB0
	private bool _checkResult; //Field offset: 0xB8

	public private ValueInput DefaultBehavior
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	[DoNotSerialize]
	[PortLabelHidden]
	public private ControlInput Enter
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	[DoNotSerialize]
	[PortLabelHidden]
	public private ControlOutput Exit
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private ValueOutput Result
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public ConditionCheck() { }

	[CompilerGenerated]
	private ControlOutput <Definition>b__18_0(Flow flow) { }

	protected virtual void Definition() { }

	[CompilerGenerated]
	public ValueInput get_DefaultBehavior() { }

	[CompilerGenerated]
	public ControlInput get_Enter() { }

	[CompilerGenerated]
	public ControlOutput get_Exit() { }

	[CompilerGenerated]
	public ValueOutput get_Result() { }

	private bool GetCheckResult(Flow flow) { }

	[CompilerGenerated]
	private void set_DefaultBehavior(ValueInput value) { }

	[CompilerGenerated]
	private void set_Enter(ControlInput value) { }

	[CompilerGenerated]
	private void set_Exit(ControlOutput value) { }

	[CompilerGenerated]
	private void set_Result(ValueOutput value) { }

}

