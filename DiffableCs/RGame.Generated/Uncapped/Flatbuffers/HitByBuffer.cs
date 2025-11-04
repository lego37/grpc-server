namespace Uncapped.Flatbuffers;

public struct HitByBuffer : IFlatbufferObject
{
	private Table __p; //Field offset: 0x0

	public int AbilityIdsLength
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

	public int HitByEntitiesLength
	{
		 get { } //Length: 96
	}

	public int HitEntitiesLength
	{
		 get { } //Length: 96
	}

	public int ProjectileHitLength
	{
		 get { } //Length: 96
	}

	public int SourceTypeLength
	{
		 get { } //Length: 96
	}

	public int SplashHitLength
	{
		 get { } //Length: 96
	}

	public HitByBuffer __assign(int _i, ByteBuffer _bb) { }

	public override void __init(int _i, ByteBuffer _bb) { }

	public uint AbilityIds(int j) { }

	public static void AddAbilityIds(FlatBufferBuilder builder, VectorOffset abilityIdsOffset) { }

	public static void AddHitByEntities(FlatBufferBuilder builder, VectorOffset hitByEntitiesOffset) { }

	public static void AddHitEntities(FlatBufferBuilder builder, VectorOffset hitEntitiesOffset) { }

	public static void AddProjectileHit(FlatBufferBuilder builder, VectorOffset projectileHitOffset) { }

	public static void AddSourceType(FlatBufferBuilder builder, VectorOffset sourceTypeOffset) { }

	public static void AddSplashHit(FlatBufferBuilder builder, VectorOffset splashHitOffset) { }

	public static VectorOffset CreateAbilityIdsVector(FlatBufferBuilder builder, UInt32[] data) { }

	public static VectorOffset CreateAbilityIdsVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes) { }

	public static VectorOffset CreateAbilityIdsVectorBlock(FlatBufferBuilder builder, ArraySegment<UInt32> data) { }

	public static VectorOffset CreateAbilityIdsVectorBlock(FlatBufferBuilder builder, UInt32[] data) { }

	public static Offset<HitByBuffer> CreateHitByBuffer(FlatBufferBuilder builder, VectorOffset hit_entitiesOffset = null, VectorOffset hit_by_entitiesOffset = null, VectorOffset source_typeOffset = null, VectorOffset ability_idsOffset = null, VectorOffset projectile_hitOffset = null, VectorOffset splash_hitOffset = null) { }

	public static VectorOffset CreateHitByEntitiesVector(FlatBufferBuilder builder, UInt32[] data) { }

	public static VectorOffset CreateHitByEntitiesVectorBlock(FlatBufferBuilder builder, UInt32[] data) { }

	public static VectorOffset CreateHitByEntitiesVectorBlock(FlatBufferBuilder builder, ArraySegment<UInt32> data) { }

	public static VectorOffset CreateHitByEntitiesVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes) { }

	public static VectorOffset CreateHitEntitiesVector(FlatBufferBuilder builder, UInt32[] data) { }

	public static VectorOffset CreateHitEntitiesVectorBlock(FlatBufferBuilder builder, UInt32[] data) { }

	public static VectorOffset CreateHitEntitiesVectorBlock(FlatBufferBuilder builder, ArraySegment<UInt32> data) { }

	public static VectorOffset CreateHitEntitiesVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes) { }

	public static VectorOffset CreateProjectileHitVector(FlatBufferBuilder builder, Boolean[] data) { }

	public static VectorOffset CreateProjectileHitVectorBlock(FlatBufferBuilder builder, Boolean[] data) { }

	public static VectorOffset CreateProjectileHitVectorBlock(FlatBufferBuilder builder, ArraySegment<Boolean> data) { }

	public static VectorOffset CreateProjectileHitVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes) { }

	public static VectorOffset CreateSourceTypeVector(FlatBufferBuilder builder, UInt32[] data) { }

	public static VectorOffset CreateSourceTypeVectorBlock(FlatBufferBuilder builder, ArraySegment<UInt32> data) { }

	public static VectorOffset CreateSourceTypeVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes) { }

	public static VectorOffset CreateSourceTypeVectorBlock(FlatBufferBuilder builder, UInt32[] data) { }

	public static VectorOffset CreateSplashHitVector(FlatBufferBuilder builder, Boolean[] data) { }

	public static VectorOffset CreateSplashHitVectorBlock(FlatBufferBuilder builder, Boolean[] data) { }

	public static VectorOffset CreateSplashHitVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes) { }

	public static VectorOffset CreateSplashHitVectorBlock(FlatBufferBuilder builder, ArraySegment<Boolean> data) { }

	public static Offset<HitByBuffer> EndHitByBuffer(FlatBufferBuilder builder) { }

	public int get_AbilityIdsLength() { }

	public override ByteBuffer get_ByteBuffer() { }

	public int get_ByteBufferPosition() { }

	public int get_HitByEntitiesLength() { }

	public int get_HitEntitiesLength() { }

	public int get_ProjectileHitLength() { }

	public int get_SourceTypeLength() { }

	public int get_SplashHitLength() { }

	public UInt32[] GetAbilityIdsArray() { }

	public Span<UInt32> GetAbilityIdsBytes() { }

	public UInt32[] GetHitByEntitiesArray() { }

	public Span<UInt32> GetHitByEntitiesBytes() { }

	public UInt32[] GetHitEntitiesArray() { }

	public Span<UInt32> GetHitEntitiesBytes() { }

	public Boolean[] GetProjectileHitArray() { }

	public Span<Boolean> GetProjectileHitBytes() { }

	public static HitByBuffer GetRootAsHitByBuffer(ByteBuffer _bb) { }

	public static HitByBuffer GetRootAsHitByBuffer(ByteBuffer _bb, HitByBuffer obj) { }

	public UInt32[] GetSourceTypeArray() { }

	public Span<UInt32> GetSourceTypeBytes() { }

	public Boolean[] GetSplashHitArray() { }

	public Span<Boolean> GetSplashHitBytes() { }

	public uint HitByEntities(int j) { }

	public uint HitEntities(int j) { }

	public bool ProjectileHit(int j) { }

	public uint SourceType(int j) { }

	public bool SplashHit(int j) { }

	public static void StartAbilityIdsVector(FlatBufferBuilder builder, int numElems) { }

	public static void StartHitByBuffer(FlatBufferBuilder builder) { }

	public static void StartHitByEntitiesVector(FlatBufferBuilder builder, int numElems) { }

	public static void StartHitEntitiesVector(FlatBufferBuilder builder, int numElems) { }

	public static void StartProjectileHitVector(FlatBufferBuilder builder, int numElems) { }

	public static void StartSourceTypeVector(FlatBufferBuilder builder, int numElems) { }

	public static void StartSplashHitVector(FlatBufferBuilder builder, int numElems) { }

	public static void ValidateVersion() { }

}

