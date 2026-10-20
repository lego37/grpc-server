namespace Uncapped;

[TypeIcon(typeof(CustomEvent))]
[UnitCategory("RGame")]
public class MoveTo : Unit
{
	[CompilerGenerated]
	private ControlInput <Enter>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private ControlOutput <Exit>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private MapMarkerDef <MoveToMarkerDef>k__BackingField; //Field offset: 0xA0
	[DoNotSerialize]
	public ValueInput IsAttackMove; //Field offset: 0xA8
	[DoNotSerialize]
	public ValueInput GameUnit; //Field offset: 0xB0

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

	[Inspectable]
	[Serialize]
	[UnitHeaderInspectable]
	public MapMarkerDef MoveToMarkerDef
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 82
	}

	public MoveTo() { }

	[CompilerGenerated]
	private ControlOutput <Definition>b__14_0(Flow flow) { }

	protected virtual void Definition() { }

	[CompilerGenerated]
	public ControlInput get_Enter() { }

	[CompilerGenerated]
	public ControlOutput get_Exit() { }

	[CompilerGenerated]
	public MapMarkerDef get_MoveToMarkerDef() { }

	[CompilerGenerated]
	private void set_Enter(ControlInput value) { }

	[CompilerGenerated]
	private void set_Exit(ControlOutput value) { }

	[CompilerGenerated]
	public void set_MoveToMarkerDef(MapMarkerDef value) { }

}

