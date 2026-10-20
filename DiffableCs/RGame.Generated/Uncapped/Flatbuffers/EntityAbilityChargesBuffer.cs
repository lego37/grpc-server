namespace Uncapped.Flatbuffers;

public struct EntityAbilityChargesBuffer : IFlatbufferObject
{
	private Table __p; //Field offset: 0x0

	public override ByteBuffer ByteBuffer
	{
		 get { } //Length: 5
	}

	public int ByteBufferPosition
	{
		 get { } //Length: 3
	}

	public int ChargesLength
	{
		 get { } //Length: 96
	}

	public Nullable<ArrayRange> Lookup
	{
		 get { } //Length: 303
	}

	public EntityAbilityChargesBuffer __assign(int _i, ByteBuffer _bb) { }

	public override void __init(int _i, ByteBuffer _bb) { }

	public static void AddCharges(FlatBufferBuilder builder, VectorOffset chargesOffset) { }

	public static void AddLookup(FlatBufferBuilder builder, Offset<ArrayRange> lookupOffset) { }

	public Nullable<SimAbilityCharge> Charges(int j) { }

	public static Offset<EntityAbilityChargesBuffer> CreateEntityAbilityChargesBuffer(FlatBufferBuilder builder, Offset<ArrayRange> lookupOffset = null, VectorOffset chargesOffset = null) { }

	public static Offset<EntityAbilityChargesBuffer> EndEntityAbilityChargesBuffer(FlatBufferBuilder builder) { }

	public override ByteBuffer get_ByteBuffer() { }

	public int get_ByteBufferPosition() { }

	public int get_ChargesLength() { }

	public Nullable<ArrayRange> get_Lookup() { }

	public static EntityAbilityChargesBuffer GetRootAsEntityAbilityChargesBuffer(ByteBuffer _bb) { }

	public static EntityAbilityChargesBuffer GetRootAsEntityAbilityChargesBuffer(ByteBuffer _bb, EntityAbilityChargesBuffer obj) { }

	public static void StartChargesVector(FlatBufferBuilder builder, int numElems) { }

	public static void StartEntityAbilityChargesBuffer(FlatBufferBuilder builder) { }

	public static void ValidateVersion() { }

}

