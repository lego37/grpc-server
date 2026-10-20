namespace Doozy.Runtime.UIManager;

public struct UIStepperSignalData
{
	[CompilerGenerated]
	private string <stepperCategory>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private string <stepperName>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private StepperState <stepperState>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private UIStepper <stepper>k__BackingField; //Field offset: 0x18

	public private UIStepper stepper
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private string stepperCategory
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private string stepperName
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private StepperState stepperState
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 112
		[CompilerGenerated]
		private set { } //Length: 876
	}

	public UIStepperSignalData(string stepperCategory, string stepperName, StepperState stepperState, UIStepper stepper = null) { }

	[CompilerGenerated]
	[IsReadOnly]
	public UIStepper get_stepper() { }

	[CompilerGenerated]
	[IsReadOnly]
	public string get_stepperCategory() { }

	[CompilerGenerated]
	[IsReadOnly]
	public string get_stepperName() { }

	[CompilerGenerated]
	[IsReadOnly]
	public StepperState get_stepperState() { }

	[CompilerGenerated]
	private void set_stepper(UIStepper value) { }

	[CompilerGenerated]
	private void set_stepperCategory(string value) { }

	[CompilerGenerated]
	private void set_stepperName(string value) { }

	[CompilerGenerated]
	private void set_stepperState(StepperState value) { }

	public virtual string ToString() { }

}

