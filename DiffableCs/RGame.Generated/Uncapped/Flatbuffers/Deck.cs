namespace Uncapped.Flatbuffers;

public struct Deck : IFlatbufferObject
{
	private Table __p; //Field offset: 0x0

	public int AbilitiesLength
	{
		 get { } //Length: 96
	}

	public override ByteBuffer ByteBuffer
	{
		 get { } //Length: 5
	}

	public int ByteBufferPosition
	{
		 get { } //Length: 3
	}

	public int EntitlementsLength
	{
		 get { } //Length: 96
	}

	public int TypesLength
	{
		 get { } //Length: 96
	}

	public Deck __assign(int _i, ByteBuffer _bb) { }

	public override void __init(int _i, ByteBuffer _bb) { }

	public uint Abilities(int j) { }

	public static void AddAbilities(FlatBufferBuilder builder, VectorOffset abilitiesOffset) { }

	public static void AddEntitlements(FlatBufferBuilder builder, VectorOffset entitlementsOffset) { }

	public static void AddTypes(FlatBufferBuilder builder, VectorOffset typesOffset) { }

	public static VectorOffset CreateAbilitiesVector(FlatBufferBuilder builder, UInt32[] data) { }

	public static VectorOffset CreateAbilitiesVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes) { }

	public static VectorOffset CreateAbilitiesVectorBlock(FlatBufferBuilder builder, ArraySegment<UInt32> data) { }

	public static VectorOffset CreateAbilitiesVectorBlock(FlatBufferBuilder builder, UInt32[] data) { }

	public static Offset<Deck> CreateDeck(FlatBufferBuilder builder, VectorOffset typesOffset = null, VectorOffset abilitiesOffset = null, VectorOffset entitlementsOffset = null) { }

	public static VectorOffset CreateEntitlementsVector(FlatBufferBuilder builder, Offset<Entitlement>[] data) { }

	public static VectorOffset CreateEntitlementsVectorBlock(FlatBufferBuilder builder, Offset<Entitlement>[] data) { }

	public static VectorOffset CreateEntitlementsVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes) { }

	public static VectorOffset CreateEntitlementsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset`1<Entitlement>> data) { }

	public static VectorOffset CreateTypesVector(FlatBufferBuilder builder, UInt32[] data) { }

	public static VectorOffset CreateTypesVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes) { }

	public static VectorOffset CreateTypesVectorBlock(FlatBufferBuilder builder, ArraySegment<UInt32> data) { }

	public static VectorOffset CreateTypesVectorBlock(FlatBufferBuilder builder, UInt32[] data) { }

	public static Offset<Deck> EndDeck(FlatBufferBuilder builder) { }

	public Nullable<Entitlement> Entitlements(int j) { }

	public int get_AbilitiesLength() { }

	public override ByteBuffer get_ByteBuffer() { }

	public int get_ByteBufferPosition() { }

	public int get_EntitlementsLength() { }

	public int get_TypesLength() { }

	public UInt32[] GetAbilitiesArray() { }

	public Span<UInt32> GetAbilitiesBytes() { }

	public static Deck GetRootAsDeck(ByteBuffer _bb, Deck obj) { }

	public static Deck GetRootAsDeck(ByteBuffer _bb) { }

	public UInt32[] GetTypesArray() { }

	public Span<UInt32> GetTypesBytes() { }

	public static void StartAbilitiesVector(FlatBufferBuilder builder, int numElems) { }

	public static void StartDeck(FlatBufferBuilder builder) { }

	public static void StartEntitlementsVector(FlatBufferBuilder builder, int numElems) { }

	public static void StartTypesVector(FlatBufferBuilder builder, int numElems) { }

	public uint Types(int j) { }

	public static void ValidateVersion() { }

}

