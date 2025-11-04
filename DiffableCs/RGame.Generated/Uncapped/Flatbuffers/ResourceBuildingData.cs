namespace Uncapped.Flatbuffers;

public struct ResourceBuildingData : IFlatbufferObject
{
	private Table __p; //Field offset: 0x0

	public uint ActiveWorkerCount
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

	public uint ExpansionOrder
	{
		 get { } //Length: 64
	}

	public bool IsBuilt
	{
		 get { } //Length: 132
	}

	public uint MaximumWorkerCount
	{
		 get { } //Length: 64
	}

	public float MaxWorkersTotalMiningTime
	{
		 get { } //Length: 65
	}

	public float MaxWorkersTotalMiningTimeLeft
	{
		 get { } //Length: 65
	}

	public bool WasDestroyed
	{
		 get { } //Length: 132
	}

	public uint WorkersBeingBuilt
	{
		 get { } //Length: 64
	}

	public int WorkerSpawnLocationsLength
	{
		 get { } //Length: 96
	}

	public int WorkerSpawnProgressLength
	{
		 get { } //Length: 96
	}

	public ResourceBuildingData __assign(int _i, ByteBuffer _bb) { }

	public override void __init(int _i, ByteBuffer _bb) { }

	public static void AddActiveWorkerCount(FlatBufferBuilder builder, uint activeWorkerCount) { }

	public static void AddExpansionOrder(FlatBufferBuilder builder, uint expansionOrder) { }

	public static void AddIsBuilt(FlatBufferBuilder builder, bool isBuilt) { }

	public static void AddMaximumWorkerCount(FlatBufferBuilder builder, uint maximumWorkerCount) { }

	public static void AddMaxWorkersTotalMiningTime(FlatBufferBuilder builder, float maxWorkersTotalMiningTime) { }

	public static void AddMaxWorkersTotalMiningTimeLeft(FlatBufferBuilder builder, float maxWorkersTotalMiningTimeLeft) { }

	public static void AddWasDestroyed(FlatBufferBuilder builder, bool wasDestroyed) { }

	public static void AddWorkersBeingBuilt(FlatBufferBuilder builder, uint workersBeingBuilt) { }

	public static void AddWorkerSpawnLocations(FlatBufferBuilder builder, VectorOffset workerSpawnLocationsOffset) { }

	public static void AddWorkerSpawnProgress(FlatBufferBuilder builder, VectorOffset workerSpawnProgressOffset) { }

	public static Offset<ResourceBuildingData> CreateResourceBuildingData(FlatBufferBuilder builder, uint active_worker_count = 0, uint workers_being_built = 0, uint maximum_worker_count = 0, float max_workers_total_mining_time = 0, float max_workers_total_mining_time_left = 0, uint expansion_order = 0, bool was_destroyed = false, bool is_built = false, VectorOffset worker_spawn_progressOffset = null, VectorOffset worker_spawn_locationsOffset = null) { }

	public static VectorOffset CreateWorkerSpawnProgressVector(FlatBufferBuilder builder, Single[] data) { }

	public static VectorOffset CreateWorkerSpawnProgressVectorBlock(FlatBufferBuilder builder, ArraySegment<Single> data) { }

	public static VectorOffset CreateWorkerSpawnProgressVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes) { }

	public static VectorOffset CreateWorkerSpawnProgressVectorBlock(FlatBufferBuilder builder, Single[] data) { }

	public static Offset<ResourceBuildingData> EndResourceBuildingData(FlatBufferBuilder builder) { }

	public uint get_ActiveWorkerCount() { }

	public override ByteBuffer get_ByteBuffer() { }

	public int get_ByteBufferPosition() { }

	public uint get_ExpansionOrder() { }

	public bool get_IsBuilt() { }

	public uint get_MaximumWorkerCount() { }

	public float get_MaxWorkersTotalMiningTime() { }

	public float get_MaxWorkersTotalMiningTimeLeft() { }

	public bool get_WasDestroyed() { }

	public uint get_WorkersBeingBuilt() { }

	public int get_WorkerSpawnLocationsLength() { }

	public int get_WorkerSpawnProgressLength() { }

	public static ResourceBuildingData GetRootAsResourceBuildingData(ByteBuffer _bb) { }

	public static ResourceBuildingData GetRootAsResourceBuildingData(ByteBuffer _bb, ResourceBuildingData obj) { }

	public Single[] GetWorkerSpawnProgressArray() { }

	public Span<Single> GetWorkerSpawnProgressBytes() { }

	public static void StartResourceBuildingData(FlatBufferBuilder builder) { }

	public static void StartWorkerSpawnLocationsVector(FlatBufferBuilder builder, int numElems) { }

	public static void StartWorkerSpawnProgressVector(FlatBufferBuilder builder, int numElems) { }

	public static void ValidateVersion() { }

	public Nullable<Vec3> WorkerSpawnLocations(int j) { }

	public float WorkerSpawnProgress(int j) { }

}

