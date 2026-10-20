namespace Uncapped.Flatbuffers;

public struct Insufficiency : IFlatbufferObject
{
	private Table __p; //Field offset: 0x0

	public uint AbilityId
	{
		 get { } //Length: 64
	}

	public uint ArmyId
	{
		 get { } //Length: 64
	}

	public override ByteBuffer ByteBuffer
	{
		 get { } //Length: 5
	}

	public int ByteBufferPosition
	{
		 get { } //Length: 3
	}

	public bool InsufficientHealth
	{
		 get { } //Length: 132
	}

	public bool InsufficientPrimaryResource
	{
		 get { } //Length: 132
	}

	public bool InsufficientSecondaryResource
	{
		 get { } //Length: 132
	}

	public bool InsufficientSupply
	{
		 get { } //Length: 132
	}

	public Insufficiency __assign(int _i, ByteBuffer _bb) { }

	public override void __init(int _i, ByteBuffer _bb) { }

	public static void AddAbilityId(FlatBufferBuilder builder, uint abilityId) { }

	public static void AddArmyId(FlatBufferBuilder builder, uint armyId) { }

	public static void AddInsufficientHealth(FlatBufferBuilder builder, bool insufficientHealth) { }

	public static void AddInsufficientPrimaryResource(FlatBufferBuilder builder, bool insufficientPrimaryResource) { }

	public static void AddInsufficientSecondaryResource(FlatBufferBuilder builder, bool insufficientSecondaryResource) { }

	public static void AddInsufficientSupply(FlatBufferBuilder builder, bool insufficientSupply) { }

	public static Offset<Insufficiency> CreateInsufficiency(FlatBufferBuilder builder, uint army_id = 0, uint ability_id = 0, bool insufficient_health = false, bool insufficient_primary_resource = false, bool insufficient_secondary_resource = false, bool insufficient_supply = false) { }

	public static Offset<Insufficiency> EndInsufficiency(FlatBufferBuilder builder) { }

	public uint get_AbilityId() { }

	public uint get_ArmyId() { }

	public override ByteBuffer get_ByteBuffer() { }

	public int get_ByteBufferPosition() { }

	public bool get_InsufficientHealth() { }

	public bool get_InsufficientPrimaryResource() { }

	public bool get_InsufficientSecondaryResource() { }

	public bool get_InsufficientSupply() { }

	public static Insufficiency GetRootAsInsufficiency(ByteBuffer _bb, Insufficiency obj) { }

	public static Insufficiency GetRootAsInsufficiency(ByteBuffer _bb) { }

	public static void StartInsufficiency(FlatBufferBuilder builder) { }

	public static void ValidateVersion() { }

}

