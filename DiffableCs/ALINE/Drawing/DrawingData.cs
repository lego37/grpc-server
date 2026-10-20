namespace Drawing;

public class DrawingData
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Comparison<Mesh> <>9__22_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal int <SortPooledMeshes>b__22_0(Mesh a, Mesh b) { }

	}

	[BurstCompile]
	public struct BuilderData : IDisposable
	{
		public static class AnyBuffersWrittenTo_0000020A$BurstDirectCall
		{
			private static IntPtr Pointer; //Field offset: 0x0
			private static IntPtr DeferredCompilation; //Field offset: 0x8

			private static AnyBuffersWrittenTo_0000020A$BurstDirectCall() { }

			public static void Constructor() { }

			private static IntPtr GetFunctionPointer() { }

			[BurstDiscard]
			private static void GetFunctionPointerDiscard(ref IntPtr unnamed_param_0) { }

			public static void Initialize() { }

			public static bool Invoke(UnsafeAppendBuffer* buffers, int numBuffers) { }

		}

		internal sealed class AnyBuffersWrittenTo_0000020A$PostfixBurstDelegate : MulticastDelegate
		{

			public AnyBuffersWrittenTo_0000020A$PostfixBurstDelegate(object unnamed_param_0, IntPtr unnamed_param_1) { }

			public override IAsyncResult BeginInvoke(UnsafeAppendBuffer* buffers, int numBuffers, AsyncCallback unnamed_param_2, object unnamed_param_3) { }

			public override bool EndInvoke(IAsyncResult unnamed_param_0) { }

			public override bool Invoke(UnsafeAppendBuffer* buffers, int numBuffers) { }

		}

		[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
		private sealed class AnyBuffersWrittenToDelegate : MulticastDelegate
		{

			public AnyBuffersWrittenToDelegate(object object, IntPtr method) { }

			public override IAsyncResult BeginInvoke(UnsafeAppendBuffer* buffers, int numBuffers, AsyncCallback callback, object object) { }

			public override bool EndInvoke(IAsyncResult result) { }

			public override bool Invoke(UnsafeAppendBuffer* buffers, int numBuffers) { }

		}

		internal struct BitPackedMeta
		{
			private const int UniqueIDBitshift = 17; //Field offset: 0x0
			private const int IsBuiltInFlagIndex = 16; //Field offset: 0x0
			private const int IndexMask = 65535; //Field offset: 0x0
			private uint flags; //Field offset: 0x0

			public int dataIndex
			{
				 get { } //Length: 4
			}

			public bool isBuiltInCommandBuilder
			{
				 get { } //Length: 10
			}

			public int uniqueID
			{
				 get { } //Length: 6
			}

			public BitPackedMeta(int dataIndex, int uniqueID, bool isBuiltInCommandBuilder) { }

			public virtual bool Equals(object obj) { }

			public int get_dataIndex() { }

			public bool get_isBuiltInCommandBuilder() { }

			public int get_uniqueID() { }

			public virtual int GetHashCode() { }

			public static bool op_Equality(BitPackedMeta lhs, BitPackedMeta rhs) { }

			public static bool op_Inequality(BitPackedMeta lhs, BitPackedMeta rhs) { }

		}

		internal struct Meta
		{
			public Hasher hasher; //Field offset: 0x0
			public RedrawScope redrawScope1; //Field offset: 0x8
			public RedrawScope redrawScope2; //Field offset: 0x18
			public int version; //Field offset: 0x28
			public bool isGizmos; //Field offset: 0x2C
			public int sceneModeVersion; //Field offset: 0x30
			public int drawOrderIndex; //Field offset: 0x34
			public Camera[] cameraTargets; //Field offset: 0x38

		}

		public static class ResetAllBuffers_0000020B$BurstDirectCall
		{
			private static IntPtr Pointer; //Field offset: 0x0
			private static IntPtr DeferredCompilation; //Field offset: 0x8

			private static ResetAllBuffers_0000020B$BurstDirectCall() { }

			public static void Constructor() { }

			private static IntPtr GetFunctionPointer() { }

			[BurstDiscard]
			private static void GetFunctionPointerDiscard(ref IntPtr unnamed_param_0) { }

			public static void Initialize() { }

			public static void Invoke(UnsafeAppendBuffer* buffers, int numBuffers) { }

		}

		internal sealed class ResetAllBuffers_0000020B$PostfixBurstDelegate : MulticastDelegate
		{

			public ResetAllBuffers_0000020B$PostfixBurstDelegate(object unnamed_param_0, IntPtr unnamed_param_1) { }

			public override IAsyncResult BeginInvoke(UnsafeAppendBuffer* buffers, int numBuffers, AsyncCallback unnamed_param_2, object unnamed_param_3) { }

			public override void EndInvoke(IAsyncResult unnamed_param_0) { }

			public override void Invoke(UnsafeAppendBuffer* buffers, int numBuffers) { }

		}

		[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
		private sealed class ResetAllBuffersToDelegate : MulticastDelegate
		{

			public ResetAllBuffersToDelegate(object object, IntPtr method) { }

			public override IAsyncResult BeginInvoke(UnsafeAppendBuffer* buffers, int numBuffers, AsyncCallback callback, object object) { }

			public override void EndInvoke(IAsyncResult result) { }

			public override void Invoke(UnsafeAppendBuffer* buffers, int numBuffers) { }

		}

		internal enum State
		{
			Free = 0,
			Reserved = 1,
			Initialized = 2,
			WaitingForSplitter = 3,
			WaitingForUserDefinedJob = 4,
		}

		private static int UniqueIDCounter; //Field offset: 0x0
		private static readonly AnyBuffersWrittenToDelegate AnyBuffersWrittenToInvoke; //Field offset: 0x8
		private static readonly ResetAllBuffersToDelegate ResetAllBuffersToInvoke; //Field offset: 0x10
		public BitPackedMeta packedMeta; //Field offset: 0x0
		public List<SubmittedMesh> meshes; //Field offset: 0x8
		public NativeArray<UnsafeAppendBuffer> commandBuffers; //Field offset: 0x10
		[CompilerGenerated]
		private State <state>k__BackingField; //Field offset: 0x20
		public bool preventDispose; //Field offset: 0x24
		private JobHandle splitterJob; //Field offset: 0x28
		private JobHandle disposeDependency; //Field offset: 0x38
		private GCHandle disposeGCHandle; //Field offset: 0x48
		public Meta meta; //Field offset: 0x50

		public UnsafeAppendBuffer* bufferPtr
		{
			 get { } //Length: 52
		}

		public private State state
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 4
			[CompilerGenerated]
			private set { } //Length: 4
		}

		private static BuilderData() { }

		[BurstCompile]
		[MonoPInvokeCallback(typeof(AnyBuffersWrittenToDelegate))]
		private static bool AnyBuffersWrittenTo(UnsafeAppendBuffer* buffers, int numBuffers) { }

		[BurstCompile]
		[MonoPInvokeCallback(typeof(AnyBuffersWrittenToDelegate))]
		public static bool AnyBuffersWrittenTo$BurstManaged(UnsafeAppendBuffer* buffers, int numBuffers) { }

		public void CheckJobDependency(DrawingData gizmos) { }

		private void ClearData() { }

		public override void Dispose() { }

		public UnsafeAppendBuffer* get_bufferPtr() { }

		[CompilerGenerated]
		[IsReadOnly]
		public State get_state() { }

		public void Init(Hasher hasher, RedrawScope frameRedrawScope, RedrawScope customRedrawScope, bool isGizmos, int drawOrderIndex, int sceneModeVersion) { }

		public void Release() { }

		public void Reserve(int dataIndex, bool isBuiltInCommandBuilder) { }

		[BurstCompile]
		[MonoPInvokeCallback(typeof(AnyBuffersWrittenToDelegate))]
		private static void ResetAllBuffers(UnsafeAppendBuffer* buffers, int numBuffers) { }

		[BurstCompile]
		[MonoPInvokeCallback(typeof(AnyBuffersWrittenToDelegate))]
		public static void ResetAllBuffers$BurstManaged(UnsafeAppendBuffer* buffers, int numBuffers) { }

		[CompilerGenerated]
		private void set_state(State value) { }

		public void Submit(DrawingData gizmos) { }

		public void SubmitWithDependency(GCHandle gcHandle, JobHandle dependency) { }

	}

	public struct BuilderDataContainer : IDisposable
	{
		private BuilderData[] data; //Field offset: 0x0

		public override void Dispose() { }

		public void DisposeCommandBuildersWithJobDependencies(DrawingData gizmos) { }

		public BuilderData Get(BitPackedMeta meta) { }

		public void Release(BitPackedMeta meta) { }

		public void ReleaseAllUnused() { }

		public BitPackedMeta Reserve(bool isBuiltInCommandBuilder) { }

		public bool StillExists(BitPackedMeta meta) { }

	}

	public class ComputeBufferMeta
	{
		public ComputeBuffer buffer; //Field offset: 0x10
		public int length; //Field offset: 0x18

		public ComputeBufferMeta() { }

	}

	internal struct Hasher : IEquatable<Hasher>
	{
		private ulong hash; //Field offset: 0x0

		public ulong Hash
		{
			 get { } //Length: 4
		}

		public static Hasher NotSupplied
		{
			 get { } //Length: 8
		}

		public void Add(T hash) { }

		public static Hasher Create(T init) { }

		public override bool Equals(Hasher other) { }

		public ulong get_Hash() { }

		public static Hasher get_NotSupplied() { }

		public virtual int GetHashCode() { }

	}

	private class MeshCompareByDrawingOrder : IComparer<RenderedMeshWithType>
	{

		public MeshCompareByDrawingOrder() { }

		public override int Compare(RenderedMeshWithType a, RenderedMeshWithType b) { }

	}

	public enum MeshType
	{
		Lines = 1,
		Solid = 2,
		Text = 4,
		Custom = 8,
		Pool = 16,
	}

	public struct MeshWithType
	{
		public Mesh mesh; //Field offset: 0x0
		public MeshType type; //Field offset: 0x8
		public ComputeBufferMeta buffer; //Field offset: 0x10
		public Bounds bounds; //Field offset: 0x18
		public int proceduralVertices; //Field offset: 0x30

	}

	public struct ProcessedBuilderData
	{
		internal struct CapturedState
		{
			public Matrix4x4 matrix; //Field offset: 0x0
			public Color color; //Field offset: 0x40

		}

		internal struct MeshBuffers
		{
			[NoAlias]
			public UnsafeAppendBuffer splitterOutput; //Field offset: 0x0
			[NoAlias]
			public UnsafeAppendBuffer solidVertices; //Field offset: 0x18
			[NoAlias]
			public UnsafeAppendBuffer solidTriangles; //Field offset: 0x30
			[NoAlias]
			public UnsafeAppendBuffer textVertices; //Field offset: 0x48
			[NoAlias]
			public UnsafeAppendBuffer textTriangles; //Field offset: 0x60
			[NoAlias]
			public UnsafeAppendBuffer capturedState; //Field offset: 0x78
			[NoAlias]
			public UnsafeAppendBuffer lineData; //Field offset: 0x90
			public Bounds bounds; //Field offset: 0xA8

			public MeshBuffers(Allocator allocator) { }

			public void Dispose() { }

		}

		internal enum Type
		{
			Invalid = 0,
			Static = 1,
			Dynamic = 2,
			Persistent = 3,
		}

		private static int SubmittedJobs; //Field offset: 0x0
		public Type type; //Field offset: 0x0
		public Meta meta; //Field offset: 0x8
		private bool submitted; //Field offset: 0x48
		public NativeArray<MeshBuffers> temporaryMeshBuffers; //Field offset: 0x50
		private JobHandle buildJob; //Field offset: 0x60
		private JobHandle splitterJob; //Field offset: 0x70
		public List<MeshWithType> meshes; //Field offset: 0x80

		public bool isValid
		{
			 get { } //Length: 7
		}

		public UnsafeAppendBuffer* splitterOutputPtr
		{
			 get { } //Length: 62
		}

		public void BuildMeshes(DrawingData gizmos) { }

		public void CollectMeshes(List<RenderedMeshWithType> meshes) { }

		public void Dispose() { }

		public bool get_isValid() { }

		public UnsafeAppendBuffer* get_splitterOutputPtr() { }

		public void Init(Type type, Meta meta) { }

		public bool IsValidForCamera(Camera camera, bool allowGizmos, bool allowCameraDefault) { }

		public void PoolDynamicMeshes(DrawingData gizmos) { }

		private void PoolMeshes(DrawingData gizmos, bool includeCustom) { }

		public void Release(DrawingData gizmos) { }

		public void Schedule(DrawingData gizmos, Camera camera) { }

		public void SchedulePersistFilter(int version, float time, int sceneModeVersion) { }

		public void SetSplitterJob(DrawingData gizmos, JobHandle splitterJob) { }

	}

	public struct ProcessedBuilderDataContainer
	{
		private ProcessedBuilderData[] data; //Field offset: 0x0
		private Stack<Int32> freeSlots; //Field offset: 0x8

		public void CollectMeshes(int versionThreshold, List<RenderedMeshWithType> meshes, Camera camera, bool allowGizmos, bool allowCameraDefault) { }

		public void Dispose(DrawingData gizmos) { }

		public void FilterOldPersistentCommands(int version, float time, int sceneModeVersion) { }

		public ProcessedBuilderData Get(int index) { }

		public void PoolDynamicMeshes(DrawingData gizmos) { }

		private void Release(DrawingData gizmos, int i) { }

		public void ReleaseAllWithHash(DrawingData gizmos, Hasher hasher) { }

		public void ReleaseDataOlderThan(DrawingData gizmos, int version) { }

		public int Reserve(Type type, Meta meta) { }

		public bool SetCustomScope(Hasher hasher, RedrawScope scope) { }

		public bool SetVersion(Hasher hasher, int version) { }

		public bool SetVersion(RedrawScope scope, int version) { }

		public void SubmitMeshes(DrawingData gizmos, Camera camera, int versionThreshold, bool allowGizmos, bool allowCameraDefault) { }

	}

	private struct Range
	{
		public int start; //Field offset: 0x0
		public int end; //Field offset: 0x4

	}

	public struct RenderedMeshWithType
	{
		public Mesh mesh; //Field offset: 0x0
		public MeshType type; //Field offset: 0x8
		public int drawingOrderIndex; //Field offset: 0xC
		public Color color; //Field offset: 0x10
		public Matrix4x4 matrix; //Field offset: 0x20
		public ComputeBufferMeta buffer; //Field offset: 0x60
		public int proceduralVertices; //Field offset: 0x68
		public Bounds bounds; //Field offset: 0x6C

	}

	public struct SubmittedMesh
	{
		public Mesh mesh; //Field offset: 0x0
		public bool temporary; //Field offset: 0x8

	}

	private static readonly MeshCompareByDrawingOrder meshSorter; //Field offset: 0x0
	internal BuilderDataContainer data; //Field offset: 0x10
	internal ProcessedBuilderDataContainer processedData; //Field offset: 0x18
	private List<RenderedMeshWithType> meshes; //Field offset: 0x28
	private List<Mesh> cachedMeshes; //Field offset: 0x30
	private List<Mesh> stagingCachedMeshes; //Field offset: 0x38
	private int lastTimeLargestCachedMeshWasUsed; //Field offset: 0x40
	internal SDFLookupData fontData; //Field offset: 0x48
	private int currentDrawOrderIndex; //Field offset: 0x68
	internal int sceneModeVersion; //Field offset: 0x6C
	public Material surfaceMaterial; //Field offset: 0x70
	public Material lineMaterial; //Field offset: 0x78
	public Material textMaterial; //Field offset: 0x80
	[CompilerGenerated]
	private int <version>k__BackingField; //Field offset: 0x88
	private int lastTickVersion; //Field offset: 0x8C
	private int lastTickVersion2; //Field offset: 0x90
	public RedrawScope frameRedrawScope; //Field offset: 0x98
	private Dictionary<Camera, Range> cameraVersions; //Field offset: 0xA8
	private Plane[] frustrumPlanes; //Field offset: 0xB0
	private MaterialPropertyBlock customMaterialProperties; //Field offset: 0xB8
	private List<Stack`1<ComputeBufferMeta>> computeBufferPool; //Field offset: 0xC0

	private int adjustedSceneModeVersion
	{
		private get { } //Length: 145
	}

	private static float CurrentTime
	{
		private get { } //Length: 254
	}

	public private int version
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	private static DrawingData() { }

	public DrawingData() { }

	private static int CeilLog2(int x) { }

	public void ClearData() { }

	private void ConfigureMaterialFeature(Material material, DetectedRenderPipeline detectedRenderPipeline) { }

	private void DiscardData(Hasher hasher) { }

	public bool Draw(Hasher hasher) { }

	public void Draw(RedrawScope scope) { }

	public bool Draw(Hasher hasher, RedrawScope scope) { }

	private int get_adjustedSceneModeVersion() { }

	private static float get_CurrentTime() { }

	[CompilerGenerated]
	public int get_version() { }

	public CommandBuilder GetBuilder(RedrawScope redrawScope, bool renderInGame = false) { }

	public CommandBuilder GetBuilder(Hasher hasher, RedrawScope redrawScope = null, bool renderInGame = false) { }

	public CommandBuilder GetBuilder(bool renderInGame = false) { }

	public CommandBuilder GetBuiltInBuilder(bool renderInGame = false) { }

	internal ComputeBufferMeta GetComputeBuffer(int minSize) { }

	internal Mesh GetMesh(int desiredVertexCount) { }

	internal int GetNextDrawOrderIndex() { }

	public static void Initialize$BuilderData_AnyBuffersWrittenTo_0000020A$BurstDirectCall() { }

	public static void Initialize$BuilderData_ResetAllBuffers_0000020B$BurstDirectCall() { }

	internal void LoadFontDataIfNecessary() { }

	private void LoadMaterials(DetectedRenderPipeline detectedRenderPipeline) { }

	internal void PoolComputeBuffer(ComputeBufferMeta buffer) { }

	internal void PoolMesh(Mesh mesh) { }

	public void Render(Camera cam, bool allowGizmos, CommandBuffer commandBuffer, bool allowCameraDefault, DetectedRenderPipeline detectedRenderPipeline) { }

	[CompilerGenerated]
	private void set_version(int value) { }

	private void SortPooledMeshes() { }

	public void TickFrame() { }

	private static Bounds TransformBoundingBox(Matrix4x4 matrix, Bounds bounds) { }

	private static void UpdateTime() { }

}

