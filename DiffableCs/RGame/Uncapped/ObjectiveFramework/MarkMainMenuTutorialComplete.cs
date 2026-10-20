namespace Uncapped.ObjectiveFramework;

[TypeIcon(typeof(CustomEvent))]
[UnitCategory("RGame")]
public class MarkMainMenuTutorialComplete : Unit
{
	[CompilerGenerated]
	private ValueInput <TutorialFlag>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private ControlInput <Enter>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private ControlOutput <Exit>k__BackingField; //Field offset: 0xA0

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

	public private ValueInput TutorialFlag
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public MarkMainMenuTutorialComplete() { }

	[CompilerGenerated]
	private ControlOutput <Definition>b__12_0(Flow flow) { }

	protected virtual void Definition() { }

	[CompilerGenerated]
	public ControlInput get_Enter() { }

	[CompilerGenerated]
	public ControlOutput get_Exit() { }

	[CompilerGenerated]
	public ValueInput get_TutorialFlag() { }

	[CompilerGenerated]
	private void set_Enter(ControlInput value) { }

	[CompilerGenerated]
	private void set_Exit(ControlOutput value) { }

	[CompilerGenerated]
	private void set_TutorialFlag(ValueInput value) { }

}

