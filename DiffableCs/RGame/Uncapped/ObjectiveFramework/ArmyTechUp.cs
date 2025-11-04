namespace Uncapped.ObjectiveFramework;

[TypeIcon(typeof(CustomEvent))]
[UnitCategory("RGame")]
public class ArmyTechUp : Unit
{
	[CompilerGenerated]
	private ValueInput <ArmyId>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private ValueInput <TechUpAbility>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private ControlInput <Enter>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private ControlOutput <Exit>k__BackingField; //Field offset: 0xA8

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

	public private ValueInput TechUpAbility
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public ArmyTechUp() { }

	[CompilerGenerated]
	private ControlOutput <Definition>b__16_0(Flow flow) { }

	protected virtual void Definition() { }

	[CompilerGenerated]
	public ValueInput get_ArmyId() { }

	[CompilerGenerated]
	public ControlInput get_Enter() { }

	[CompilerGenerated]
	public ControlOutput get_Exit() { }

	[CompilerGenerated]
	public ValueInput get_TechUpAbility() { }

	[CompilerGenerated]
	private void set_ArmyId(ValueInput value) { }

	[CompilerGenerated]
	private void set_Enter(ControlInput value) { }

	[CompilerGenerated]
	private void set_Exit(ControlOutput value) { }

	[CompilerGenerated]
	private void set_TechUpAbility(ValueInput value) { }

}

