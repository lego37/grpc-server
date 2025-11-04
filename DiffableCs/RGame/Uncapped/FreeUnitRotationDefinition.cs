namespace Uncapped;

public class FreeUnitRotationDefinition
{
	[DateTimeDisplayConfig(TimeManagement = EditorTimeConfigurationForDateTime::ReadOnly (1))]
	public UncappedDateTime StartTime; //Field offset: 0x10
	[SerializeField]
	private IntKey<UnitType>[] _coreUnits; //Field offset: 0x18
	[SerializeField]
	private IntKey<UnitType>[] _foundryUnits; //Field offset: 0x20
	[SerializeField]
	private IntKey<UnitType>[] _advancedFoundryUnits; //Field offset: 0x28
	[SerializeField]
	private IntKey<UnitType>[] _starforgeUnits; //Field offset: 0x30
	[SerializeField]
	private IntKey<UnitType>[] _advancedStarforgeUnits; //Field offset: 0x38

	public IntKey<UnitType>[] AdvancedFoundryUnits
	{
		 get { } //Length: 5
	}

	public IntKey<UnitType>[] AdvancedStarforgeUnits
	{
		 get { } //Length: 5
	}

	public IntKey<UnitType>[] CoreUnits
	{
		 get { } //Length: 5
	}

	public IntKey<UnitType>[] FoundryUnits
	{
		 get { } //Length: 5
	}

	public IntKey<UnitType>[] StarforgeUnits
	{
		 get { } //Length: 5
	}

	public FreeUnitRotationDefinition() { }

	public IntKey<UnitType>[] get_AdvancedFoundryUnits() { }

	public IntKey<UnitType>[] get_AdvancedStarforgeUnits() { }

	public IntKey<UnitType>[] get_CoreUnits() { }

	public IntKey<UnitType>[] get_FoundryUnits() { }

	public IntKey<UnitType>[] get_StarforgeUnits() { }

	public FreeUnitRotationConfig ToProto(ServiceDataConfig serviceConfig) { }

}

