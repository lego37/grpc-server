namespace Uncapped.Flatbuffers;

public struct Entitlement : IFlatbufferObject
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

	public int CosmeticAssetKeysLength
	{
		 get { } //Length: 96
	}

	public uint InventoryServiceId
	{
		 get { } //Length: 64
	}

	public Entitlement __assign(int _i, ByteBuffer _bb) { }

	public override void __init(int _i, ByteBuffer _bb) { }

	public static void AddCosmeticAssetKeys(FlatBufferBuilder builder, VectorOffset cosmeticAssetKeysOffset) { }

	public static void AddInventoryServiceId(FlatBufferBuilder builder, uint inventoryServiceId) { }

	public uint CosmeticAssetKeys(int j) { }

	public static VectorOffset CreateCosmeticAssetKeysVector(FlatBufferBuilder builder, UInt32[] data) { }

	public static VectorOffset CreateCosmeticAssetKeysVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes) { }

	public static VectorOffset CreateCosmeticAssetKeysVectorBlock(FlatBufferBuilder builder, ArraySegment<UInt32> data) { }

	public static VectorOffset CreateCosmeticAssetKeysVectorBlock(FlatBufferBuilder builder, UInt32[] data) { }

	public static Offset<Entitlement> CreateEntitlement(FlatBufferBuilder builder, uint inventory_service_id = 0, VectorOffset cosmetic_asset_keysOffset = null) { }

	public static Offset<Entitlement> EndEntitlement(FlatBufferBuilder builder) { }

	public override ByteBuffer get_ByteBuffer() { }

	public int get_ByteBufferPosition() { }

	public int get_CosmeticAssetKeysLength() { }

	public uint get_InventoryServiceId() { }

	public UInt32[] GetCosmeticAssetKeysArray() { }

	public Span<UInt32> GetCosmeticAssetKeysBytes() { }

	public static Entitlement GetRootAsEntitlement(ByteBuffer _bb, Entitlement obj) { }

	public static Entitlement GetRootAsEntitlement(ByteBuffer _bb) { }

	public static void StartCosmeticAssetKeysVector(FlatBufferBuilder builder, int numElems) { }

	public static void StartEntitlement(FlatBufferBuilder builder) { }

	public static void ValidateVersion() { }

}

