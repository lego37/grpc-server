namespace Uncapped.ObjectiveFramework;

[TypeIcon(typeof(CustomEvent))]
[UnitCategory("RGame")]
public class HighlightDeckEdit : Unit
{
	internal enum HighlightTarget
	{
		UnitSlot = 0,
		AbilitySlot = 1,
		PracticeButton = 2,
		BackButton = 3,
		None = 4,
	}

	[CompilerGenerated]
	private ValueInput <Target>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private ValueInput <Slot>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private ValueInput <StepDefinition>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private ValueInput <Mandatory>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private ValueOutput <HighlighterInstance>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	private ValueOutput <Success>k__BackingField; //Field offset: 0xB8
	private UIObject _instance; //Field offset: 0xC0
	private bool _success; //Field offset: 0xC8
	[CompilerGenerated]
	private ControlInput <Enter>k__BackingField; //Field offset: 0xD0
	[CompilerGenerated]
	private ControlOutput <Exit>k__BackingField; //Field offset: 0xD8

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

	public private ValueOutput HighlighterInstance
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private ValueInput Mandatory
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private ValueInput Slot
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private ValueInput StepDefinition
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private ValueOutput Success
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private ValueInput Target
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public HighlightDeckEdit() { }

	[CompilerGenerated]
	private ControlOutput <Definition>b__35_0(Flow flow) { }

	protected virtual void Definition() { }

	[CompilerGenerated]
	public ControlInput get_Enter() { }

	[CompilerGenerated]
	public ControlOutput get_Exit() { }

	[CompilerGenerated]
	public ValueOutput get_HighlighterInstance() { }

	[CompilerGenerated]
	public ValueInput get_Mandatory() { }

	[CompilerGenerated]
	public ValueInput get_Slot() { }

	[CompilerGenerated]
	public ValueInput get_StepDefinition() { }

	[CompilerGenerated]
	public ValueOutput get_Success() { }

	[CompilerGenerated]
	public ValueInput get_Target() { }

	private UIObject GetHighlighter(Flow flow) { }

	private bool GetSuccess(Flow flow) { }

	[CompilerGenerated]
	private void set_Enter(ControlInput value) { }

	[CompilerGenerated]
	private void set_Exit(ControlOutput value) { }

	[CompilerGenerated]
	private void set_HighlighterInstance(ValueOutput value) { }

	[CompilerGenerated]
	private void set_Mandatory(ValueInput value) { }

	[CompilerGenerated]
	private void set_Slot(ValueInput value) { }

	[CompilerGenerated]
	private void set_StepDefinition(ValueInput value) { }

	[CompilerGenerated]
	private void set_Success(ValueOutput value) { }

	[CompilerGenerated]
	private void set_Target(ValueInput value) { }

}

