namespace MagicaCloth2;

public class ClothProcess : IDisposable, IValid, ITransform
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<Int32> <>9__14_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <UpdateRendererUse>b__14_0(int handle) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass8_0
	{
		public CancellationToken ct; //Field offset: 0x10
		public VirtualMesh proxyMesh; //Field offset: 0x18
		public ClothProcess <>4__this; //Field offset: 0x20
		public List<RenderMeshInfo> renderMeshInfos; //Field offset: 0x28

		public <>c__DisplayClass8_0() { }

		internal void <BuildAsync>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass8_1
	{
		public SelectionData selectionData; //Field offset: 0x10
		public bool usePaintMap; //Field offset: 0x18
		public List<PaintMapData> paintMapDataList; //Field offset: 0x20
		public ClothSerializeData sdata; //Field offset: 0x28
		public <>c__DisplayClass8_0 CS$<>8__locals1; //Field offset: 0x30

		public <>c__DisplayClass8_1() { }

		internal void <BuildAsync>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass98_0
	{
		public HashSet<Transform> transformSet; //Field offset: 0x10

		public <>c__DisplayClass98_0() { }

		internal void <GetUsedTransform>b__0(int handle) { }

		internal void <GetUsedTransform>b__1(TransformRecord rd) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass99_0
	{
		public Dictionary<Int32, Transform> replaceDict; //Field offset: 0x10

		public <>c__DisplayClass99_0() { }

		internal void <ReplaceTransform>b__0(int handle) { }

		internal void <ReplaceTransform>b__1(TransformRecord rd) { }

	}

	[CompilerGenerated]
	private struct <BuildAsync>d__8 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public CancellationToken ct; //Field offset: 0x20
		public ClothProcess <>4__this; //Field offset: 0x28
		private <>c__DisplayClass8_1 <>8__1; //Field offset: 0x30
		private <>c__DisplayClass8_0 <>8__2; //Field offset: 0x38
		private MagicaCloth <syncCloth>5__2; //Field offset: 0x40
		private TaskAwaiter <>u__1; //Field offset: 0x48
		private int <timeOutCount>5__3; //Field offset: 0x50

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	internal enum ClothType
	{
		MeshCloth = 0,
		BoneCloth = 1,
	}

	[BurstCompile]
	private struct GenerateSelectionJob : IJobParallelFor
	{
		public int offset; //Field offset: 0x0
		[NativeDisableParallelForRestriction]
		[WriteOnly]
		public NativeArray<float3> positionList; //Field offset: 0x8
		[NativeDisableParallelForRestriction]
		[WriteOnly]
		public NativeArray<VertexAttribute> attributeList; //Field offset: 0x18
		public int attributeMapWidth; //Field offset: 0x28
		public float4x4 toM; //Field offset: 0x2C
		public int2 xySize; //Field offset: 0x6C
		public ExBitFlag8 attributeReadFlag; //Field offset: 0x74
		[ReadOnly]
		public NativeArray<Color32> attributeMapData; //Field offset: 0x78
		[ReadOnly]
		public NativeArray<float2> uvs; //Field offset: 0x88
		[ReadOnly]
		public NativeArray<float3> vertexs; //Field offset: 0x98

		public override void Execute(int vindex) { }

	}

	internal class PaintMapData
	{
		public const byte ReadFlag_Fixed = 1; //Field offset: 0x0
		public const byte ReadFlag_Move = 2; //Field offset: 0x0
		public const byte ReadFlag_Limit = 4; //Field offset: 0x0
		public Color32[] paintData; //Field offset: 0x10
		public int paintMapWidth; //Field offset: 0x18
		public int paintMapHeight; //Field offset: 0x1C
		public ExBitFlag8 paintReadFlag; //Field offset: 0x20

		public PaintMapData() { }

	}

	internal class RenderMeshInfo
	{
		public int renderHandle; //Field offset: 0x10
		public VirtualMesh renderMesh; //Field offset: 0x18
		public DataChunk mappingChunk; //Field offset: 0x20

		public RenderMeshInfo() { }

	}

	public const int State_CullingInvisible = 7; //Field offset: 0x0
	public const int State_Valid = 0; //Field offset: 0x0
	public const int State_Enable = 1; //Field offset: 0x0
	public const int State_ParameterDirty = 2; //Field offset: 0x0
	public const int State_InitComplete = 3; //Field offset: 0x0
	public const int State_Build = 4; //Field offset: 0x0
	public const int State_Running = 5; //Field offset: 0x0
	public const int State_DisableAutoBuild = 6; //Field offset: 0x0
	public const int State_CullingKeep = 8; //Field offset: 0x0
	[CompilerGenerated]
	private MagicaCloth <cloth>k__BackingField; //Field offset: 0x10
	internal BitField32 stateFlag; //Field offset: 0x18
	[CompilerGenerated]
	private TransformRecord <clothTransformRecord>k__BackingField; //Field offset: 0x20
	private List<Int32> renderHandleList; //Field offset: 0x28
	internal RenderSetupData boneClothSetupData; //Field offset: 0x30
	internal List<RenderMeshInfo> renderMeshInfoList; //Field offset: 0x38
	internal List<TransformRecord> customSkinningBoneRecords; //Field offset: 0x40
	[CompilerGenerated]
	private TransformRecord <normalAdjustmentTransformRecord>k__BackingField; //Field offset: 0x48
	internal ResultCode result; //Field offset: 0x50
	[CompilerGenerated]
	private ClothType <clothType>k__BackingField; //Field offset: 0x58
	private ReductionSettings reductionSettings; //Field offset: 0x60
	[CompilerGenerated]
	private ClothParameters <parameters>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private VirtualMesh <ProxyMesh>k__BackingField; //Field offset: 0x328
	internal List<ColliderComponent> colliderList; //Field offset: 0x330
	[CompilerGenerated]
	private int <TeamId>k__BackingField; //Field offset: 0x338
	internal ConstraintData inertiaConstraintData; //Field offset: 0x340
	internal ConstraintData distanceConstraintData; //Field offset: 0x348
	internal ConstraintData bendingConstraintData; //Field offset: 0x350
	internal Animator cullingAnimator; //Field offset: 0x358
	internal List<Renderer> cullingAnimatorRenderers; //Field offset: 0x360
	private CancellationTokenSource cts; //Field offset: 0x368
	private object lockObject; //Field offset: 0x370
	private object lockState; //Field offset: 0x378
	private int suspendCounter; //Field offset: 0x380
	private bool isDestory; //Field offset: 0x384
	private bool isBuild; //Field offset: 0x385

	public internal MagicaCloth cloth
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 82
	}

	internal TransformRecord clothTransformRecord
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	internal ClothType clothType
	{
		[CompilerGenerated]
		internal get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	internal int ColliderCapacity
	{
		internal get { } //Length: 68
	}

	public bool HasProxyMesh
	{
		 get { } //Length: 72
	}

	public bool IsEnable
	{
		 get { } //Length: 137
	}

	public string Name
	{
		 get { } //Length: 257
	}

	internal TransformRecord normalAdjustmentTransformRecord
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private ClothParameters parameters
	{
		[CompilerGenerated]
		 get { } //Length: 151
		[CompilerGenerated]
		private set { } //Length: 136
	}

	public private VirtualMesh ProxyMesh
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public ResultCode Result
	{
		 get { } //Length: 5
	}

	public private int TeamId
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public ClothProcess() { }

	private void AddBoneCloth(List<Transform> rootTransforms, BoneConnectionMode connectionMode) { }

	private int AddRenderer(Renderer ren) { }

	internal bool AutoBuild() { }

	[AsyncStateMachine(typeof(<BuildAsync>d__8))]
	private Task BuildAsync(CancellationToken ct) { }

	internal void DataUpdate() { }

	internal void DecrementSuspendCounter() { }

	public override void Dispose() { }

	private void DisposeInternal() { }

	internal void EndUse() { }

	internal bool GenerateBoneClothSelection() { }

	internal bool GenerateInitialization() { }

	public ResultCode GeneratePaintMapDataList(List<PaintMapData> dataList) { }

	public ResultCode GenerateSelectionDataFromPaintMap(TransformRecord clothTransformRecord, VirtualMesh renderMesh, PaintMapData paintMapData, out SelectionData selectionData) { }

	[CompilerGenerated]
	public MagicaCloth get_cloth() { }

	[CompilerGenerated]
	internal TransformRecord get_clothTransformRecord() { }

	[CompilerGenerated]
	internal ClothType get_clothType() { }

	internal int get_ColliderCapacity() { }

	public bool get_HasProxyMesh() { }

	public bool get_IsEnable() { }

	public string get_Name() { }

	[CompilerGenerated]
	internal TransformRecord get_normalAdjustmentTransformRecord() { }

	[CompilerGenerated]
	public ClothParameters get_parameters() { }

	[CompilerGenerated]
	public VirtualMesh get_ProxyMesh() { }

	public ResultCode get_Result() { }

	[CompilerGenerated]
	public int get_TeamId() { }

	internal int GetColliderIndex(ColliderComponent col) { }

	public RenderMeshInfo GetRenderMeshInfo(int index) { }

	public BitField32 GetStateFlag() { }

	internal int GetSuspendCounter() { }

	public override void GetUsedTransform(HashSet<Transform> transformSet) { }

	internal void IncrementSuspendCounter() { }

	internal void Init() { }

	public bool IsCullingInvisible() { }

	public bool IsCullingKeep() { }

	public bool IsState(int state) { }

	public override bool IsValid() { }

	public override void ReplaceTransform(Dictionary<Int32, Transform> replaceDict) { }

	[CompilerGenerated]
	internal void set_cloth(MagicaCloth value) { }

	[CompilerGenerated]
	private void set_clothTransformRecord(TransformRecord value) { }

	[CompilerGenerated]
	private void set_clothType(ClothType value) { }

	[CompilerGenerated]
	private void set_normalAdjustmentTransformRecord(TransformRecord value) { }

	[CompilerGenerated]
	private void set_parameters(ClothParameters value) { }

	[CompilerGenerated]
	private void set_ProxyMesh(VirtualMesh value) { }

	[CompilerGenerated]
	private void set_TeamId(int value) { }

	public void SetState(int state, bool sw) { }

	internal bool StartBuild() { }

	internal void StartUse() { }

	internal void SyncParameters() { }

	internal void UpdateCullingAnimatorAndRenderers() { }

	internal void UpdateRendererUse() { }

}

