namespace Uncapped.ObjectiveFramework;

[TypeIcon(typeof(CustomEvent))]
[UnitCategory("RGame")]
public class EndMainMenuTutorial : Unit
{
	[CompilerGenerated]
	private ControlInput <Enter>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private ControlOutput <Exit>k__BackingField; //Field offset: 0x98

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

	public EndMainMenuTutorial() { }

	[CompilerGenerated]
	private ControlOutput <Definition>b__8_0(Flow flow) { }

	protected virtual void Definition() { }

	[CompilerGenerated]
	public ControlInput get_Enter() { }

	[CompilerGenerated]
	public ControlOutput get_Exit() { }

	[CompilerGenerated]
	private void set_Enter(ControlInput value) { }

	[CompilerGenerated]
	private void set_Exit(ControlOutput value) { }

}

