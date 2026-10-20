namespace Uncapped.Flatbuffers;

public struct AbilityUseTrack : IFlatbufferObject
{
	private Table __p; //Field offset: 0x0

	public int AbilityKey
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

	public int Count
	{
		 get { } //Length: 64
	}

	public AbilityUseTrack __assign(int _i, ByteBuffer _bb) { }

	public override void __init(int _i, ByteBuffer _bb) { }

	public static void AddAbilityKey(FlatBufferBuilder builder, int abilityKey) { }

	public static void AddArmyId(FlatBufferBuilder builder, uint armyId) { }

	public static void AddCount(FlatBufferBuilder builder, int count) { }

	public static Offset<AbilityUseTrack> CreateAbilityUseTrack(FlatBufferBuilder builder, uint army_id = 0, int ability_key = 0, int count = 0) { }

	public static Offset<AbilityUseTrack> EndAbilityUseTrack(FlatBufferBuilder builder) { }

	public int get_AbilityKey() { }

	public uint get_ArmyId() { }

	public override ByteBuffer get_ByteBuffer() { }

	public int get_ByteBufferPosition() { }

	public int get_Count() { }

	public static AbilityUseTrack GetRootAsAbilityUseTrack(ByteBuffer _bb) { }

	public static AbilityUseTrack GetRootAsAbilityUseTrack(ByteBuffer _bb, AbilityUseTrack obj) { }

	public static void StartAbilityUseTrack(FlatBufferBuilder builder) { }

	public static void ValidateVersion() { }

}

