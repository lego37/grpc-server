namespace Uncapped.ObjectiveFramework;

[TypeIcon(typeof(CustomEvent))]
[UnitCategory("RGame")]
public class SpawnUnitTypeOnMarker : Unit
{
	[CompilerGenerated]
	private ValueInput <MapMarker>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private ValueInput <UnitDefinition>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private ValueInput <Count>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private ValueInput <SpawnAsArmyId>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private ControlInput <Enter>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	private ControlOutput <Exit>k__BackingField; //Field offset: 0xB8

	public private ValueInput Count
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

	public private ValueInput MapMarker
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private ValueInput SpawnAsArmyId
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private ValueInput UnitDefinition
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public SpawnUnitTypeOnMarker() { }

	[CompilerGenerated]
	private ControlOutput <Definition>b__24_0(Flow flow) { }

	protected virtual void Definition() { }

	[CompilerGenerated]
	public ValueInput get_Count() { }

	[CompilerGenerated]
	public ControlInput get_Enter() { }

	[CompilerGenerated]
	public ControlOutput get_Exit() { }

	[CompilerGenerated]
	public ValueInput get_MapMarker() { }

	[CompilerGenerated]
	public ValueInput get_SpawnAsArmyId() { }

	[CompilerGenerated]
	public ValueInput get_UnitDefinition() { }

	[CompilerGenerated]
	private void set_Count(ValueInput value) { }

	[CompilerGenerated]
	private void set_Enter(ControlInput value) { }

	[CompilerGenerated]
	private void set_Exit(ControlOutput value) { }

	[CompilerGenerated]
	private void set_MapMarker(ValueInput value) { }

	[CompilerGenerated]
	private void set_SpawnAsArmyId(ValueInput value) { }

	[CompilerGenerated]
	private void set_UnitDefinition(ValueInput value) { }

}

