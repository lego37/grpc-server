namespace Uncapped.ObjectiveFramework;

[TypeIcon(typeof(CustomEvent))]
[UnitCategory("RGame")]
public class AttackMoveLastProducedUnitsToMarker : Unit
{
	[CompilerGenerated]
	private ValueInput <TargetMapMarker>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private ValueInput <ArmyId>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private ValueInput <PerspectiveArmyId>k__BackingField; //Field offset: 0xA0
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

	public private ValueInput PerspectiveArmyId
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private ValueInput TargetMapMarker
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public AttackMoveLastProducedUnitsToMarker() { }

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
	public ValueInput get_PerspectiveArmyId() { }

	[CompilerGenerated]
	public ValueInput get_TargetMapMarker() { }

	[CompilerGenerated]
	private void set_ArmyId(ValueInput value) { }

	[CompilerGenerated]
	private void set_Enter(ControlInput value) { }

	[CompilerGenerated]
	private void set_Exit(ControlOutput value) { }

	[CompilerGenerated]
	private void set_PerspectiveArmyId(ValueInput value) { }

	[CompilerGenerated]
	private void set_TargetMapMarker(ValueInput value) { }

}

