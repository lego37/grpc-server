namespace Uncapped.ObjectiveFramework;

[TypeIcon(typeof(CustomEvent))]
[UnitCategory("RGame")]
public class HighlightCounterSquare : Unit
{
	[CompilerGenerated]
	private ValueInput <SmallVsAntiBig>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private ValueInput <BigVsSplash>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private ValueInput <SplashVsSmall>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private ValueInput <AntiBigVsBig>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private ControlInput <Enter>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	private ControlOutput <Exit>k__BackingField; //Field offset: 0xB8

	public private ValueInput AntiBigVsBig
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private ValueInput BigVsSplash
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

	public private ValueInput SmallVsAntiBig
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private ValueInput SplashVsSmall
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public HighlightCounterSquare() { }

	[CompilerGenerated]
	private ControlOutput <Definition>b__24_0(Flow flow) { }

	protected virtual void Definition() { }

	[CompilerGenerated]
	public ValueInput get_AntiBigVsBig() { }

	[CompilerGenerated]
	public ValueInput get_BigVsSplash() { }

	[CompilerGenerated]
	public ControlInput get_Enter() { }

	[CompilerGenerated]
	public ControlOutput get_Exit() { }

	[CompilerGenerated]
	public ValueInput get_SmallVsAntiBig() { }

	[CompilerGenerated]
	public ValueInput get_SplashVsSmall() { }

	[CompilerGenerated]
	private void set_AntiBigVsBig(ValueInput value) { }

	[CompilerGenerated]
	private void set_BigVsSplash(ValueInput value) { }

	[CompilerGenerated]
	private void set_Enter(ControlInput value) { }

	[CompilerGenerated]
	private void set_Exit(ControlOutput value) { }

	[CompilerGenerated]
	private void set_SmallVsAntiBig(ValueInput value) { }

	[CompilerGenerated]
	private void set_SplashVsSmall(ValueInput value) { }

}

