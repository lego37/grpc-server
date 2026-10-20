namespace Uncapped;

public class ExecuteCommandEntityTypeData
{
	[CompilerGenerated]
	private readonly IEnumerable<UInt32> <Casters>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly uint <AbilityId>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly IntKey<UnitType> <UnitType>k__BackingField; //Field offset: 0x1C

	public uint AbilityId
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public IEnumerable<UInt32> Casters
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IntKey<UnitType> UnitType
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public ExecuteCommandEntityTypeData(IEnumerable<UInt32> casters, uint abilityId, IntKey<UnitType> unitType) { }

	[CompilerGenerated]
	public uint get_AbilityId() { }

	[CompilerGenerated]
	public IEnumerable<UInt32> get_Casters() { }

	[CompilerGenerated]
	public IntKey<UnitType> get_UnitType() { }

	public ExecuteCommandEntityTypeData ToProto() { }

}

