namespace Uncapped;

public class PingType : IntegerElement<PingType, PingTable>
{
	[Flags]
	internal enum CadenceType
	{
		None = 0,
		Global = 2,
		Additional = 4,
	}

	internal class DisplayVariant
	{
		[SerializeReference]
		public ICastableCondition Prerequisite; //Field offset: 0x10
		public AbilityGroup AbilityGroup; //Field offset: 0x18
		public LocalizedString DisplayName; //Field offset: 0x20
		public Sprite Icon; //Field offset: 0x28
		public IntKey<AlertEventRequirementElement> AlertEvent; //Field offset: 0x30
		[SerializeReference]
		public ICastPositionResolver PositionResolver; //Field offset: 0x38

		public DisplayVariant() { }

	}

	public static CadenceType[] CadenceTypes; //Field offset: 0x0
	public string Name; //Field offset: 0x18
	[Tooltip("Specify which cadences apply to this ping - use the various ping cadence rules set in GlobalConfigDefinition to define the cadences")]
	public CadenceType Cadences; //Field offset: 0x20
	[SerializeReference]
	public ICastableCondition CastableCondition; //Field offset: 0x28
	public DisplayVariant[] DisplayVariants; //Field offset: 0x30

	private static PingType() { }

	public PingType() { }

	public bool CanCast(Simulation simulation) { }

	public Nullable<Vector3> DetermineCastPosition(Simulation simulation, MapSystem mapSystem, Vector3 mapInputPosition) { }

	public DisplayVariant GetActiveDisplay(Simulation simulation, SimPlayer simPlayer) { }

	public virtual string GetName() { }

}

