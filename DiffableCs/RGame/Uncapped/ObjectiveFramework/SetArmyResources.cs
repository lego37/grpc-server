namespace Uncapped.ObjectiveFramework;

[TypeIcon(typeof(CustomEvent))]
[UnitCategory("RGame")]
public class SetArmyResources : Unit
{
	[CompilerGenerated]
	private ValueInput <Primary>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private ValueInput <Secondary>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private ValueInput <ArmyId>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private ControlInput <Enter>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private ControlOutput <Exit>k__BackingField; //Field offset: 0xB0

	public private ValueInput ArmyId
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

	public private ValueInput Primary
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private ValueInput Secondary
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public SetArmyResources() { }

	[CompilerGenerated]
	private ControlOutput <Definition>b__20_0(Flow flow) { }

	protected virtual void Definition() { }

	[CompilerGenerated]
	public ValueInput get_ArmyId() { }

	[CompilerGenerated]
	public ControlInput get_Enter() { }

	[CompilerGenerated]
	public ControlOutput get_Exit() { }

	[CompilerGenerated]
	public ValueInput get_Primary() { }

	[CompilerGenerated]
	public ValueInput get_Secondary() { }

	[CompilerGenerated]
	private void set_ArmyId(ValueInput value) { }

	[CompilerGenerated]
	private void set_Enter(ControlInput value) { }

	[CompilerGenerated]
	private void set_Exit(ControlOutput value) { }

	[CompilerGenerated]
	private void set_Primary(ValueInput value) { }

	[CompilerGenerated]
	private void set_Secondary(ValueInput value) { }

}

