namespace Drawing;

[BurstCompile]
public struct CommandBuilder : IDisposable
{
	private struct BoxData
	{
		public float3 center; //Field offset: 0x0
		public float3 size; //Field offset: 0xC

	}

	[BurstCompile(FloatMode = FloatMode::Fast (3))]
	public struct Builder : IJob
	{
		internal struct TextVertex
		{
			public float3 position; //Field offset: 0x0
			public Color32 color; //Field offset: 0xC
			public float2 uv; //Field offset: 0x10

		}

		internal struct Vertex
		{
			public float3 position; //Field offset: 0x0
			public float3 uv2; //Field offset: 0xC
			public Color32 color; //Field offset: 0x18
			public float2 uv; //Field offset: 0x1C

		}

		public const int MaxStackSize = 32; //Field offset: 0x0
		private static readonly float4[] BoxVertices; //Field offset: 0x0
		private const int JoinHintZeroOffset = 32768; //Field offset: 0x0
		private const float MaxCirclePixelError = 0,5; //Field offset: 0x0
		private static readonly Int32[] BoxTriangles; //Field offset: 0x8
		[NativeDisableUnsafePtrRestriction]
		public MeshBuffers* buffers; //Field offset: 0x0
		[NativeDisableUnsafePtrRestriction]
		public SDFCharacter* characterInfo; //Field offset: 0x8
		public int characterInfoLength; //Field offset: 0x10
		public Color32 currentColor; //Field offset: 0x14
		public float4x4 currentMatrix; //Field offset: 0x18
		public LineWidthData currentLineWidthData; //Field offset: 0x58
		private float3 minBounds; //Field offset: 0x60
		private float3 maxBounds; //Field offset: 0x6C
		public float3 cameraPosition; //Field offset: 0x78
		public Quaternion cameraRotation; //Field offset: 0x84
		public float2 cameraDepthToPixelSize; //Field offset: 0x94
		public bool cameraIsOrthographic; //Field offset: 0x9C

		private static Builder() { }

		private static void Add(UnsafeAppendBuffer* buffer, T value) { }

		private void AddBox(BoxData box) { }

		private void AddCircle(CircleData circle) { }

		private void AddCircle(CircleXZData circle) { }

		private void AddDisc(CircleXZData circle) { }

		private void AddDisc(CircleData circle) { }

		private void AddLine(LineData line) { }

		private void AddLineRaw(float3 a, float3 b) { }

		private void AddPlane(PlaneData plane) { }

		private void AddSphereOutline(SphereData circle) { }

		private void AddText(UInt16* text, TextData textData, Color32 color) { }

		private void AddText3D(UInt16* text, TextData3D textData, Color32 color) { }

		private void AddTextInternal(UInt16* text, float3 pivot, float3 right, float3 up, LabelAlignment alignment, float size, bool sizeIsInPixels, int numCharacters, Color32 color) { }

		private int CircleSteps(float3 center, float radius, float maxPixelError) { }

		public override void Execute() { }

		private void Join(int lineIndex) { }

		public void Next(ref Reader reader, ref NativeArray<float4x4>& matrixStack, ref NativeArray<Color32>& colorStack, ref NativeArray<LineWidthData>& lineWidthStack, ref int matrixStackSize, ref int colorStackSize, ref int lineWidthStackSize) { }

		private static float3 PerspectiveDivide(float4 p) { }

		private static void Reserve(UnsafeAppendBuffer* buffer, int size) { }

	}

	private struct CircleData
	{
		public float3 center; //Field offset: 0x0
		public float3 normal; //Field offset: 0xC
		public float radius; //Field offset: 0x18

	}

	private struct CircleXZData
	{
		public float3 center; //Field offset: 0x0
		public float radius; //Field offset: 0xC
		public float startAngle; //Field offset: 0x10
		public float endAngle; //Field offset: 0x14

	}

	private enum Command
	{
		PushColorInline = 256,
		PushColor = 0,
		PopColor = 1,
		PushMatrix = 2,
		PushSetMatrix = 3,
		PopMatrix = 4,
		Line = 5,
		Circle = 6,
		CircleXZ = 7,
		Disc = 8,
		DiscXZ = 9,
		SphereOutline = 10,
		Box = 11,
		WirePlane = 12,
		PushPersist = 13,
		PopPersist = 14,
		Text = 15,
		Text3D = 16,
		PushLineWidth = 17,
		PopLineWidth = 18,
		CaptureState = 19,
	}

	[BurstCompile]
	private class JobWireMesh
	{
		public static class Execute_000000EC$BurstDirectCall
		{
			private static IntPtr Pointer; //Field offset: 0x0
			private static IntPtr DeferredCompilation; //Field offset: 0x8

			private static Execute_000000EC$BurstDirectCall() { }

			public static void Constructor() { }

			private static IntPtr GetFunctionPointer() { }

			[BurstDiscard]
			private static void GetFunctionPointerDiscard(ref IntPtr unnamed_param_0) { }

			public static void Initialize() { }

			public static void Invoke(ref MeshData rawMeshData, ref CommandBuilder draw) { }

		}

		internal sealed class Execute_000000EC$PostfixBurstDelegate : MulticastDelegate
		{

			public Execute_000000EC$PostfixBurstDelegate(object unnamed_param_0, IntPtr unnamed_param_1) { }

			public override IAsyncResult BeginInvoke(ref MeshData rawMeshData, ref CommandBuilder draw, AsyncCallback unnamed_param_2, object unnamed_param_3) { }

			public override void EndInvoke(IAsyncResult unnamed_param_0) { }

			public override void Invoke(ref MeshData rawMeshData, ref CommandBuilder draw) { }

		}

		[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
		internal sealed class JobWireMeshDelegate : MulticastDelegate
		{

			public JobWireMeshDelegate(object object, IntPtr method) { }

			public override IAsyncResult BeginInvoke(ref MeshData rawMeshData, ref CommandBuilder draw, AsyncCallback callback, object object) { }

			public override void EndInvoke(ref MeshData rawMeshData, ref CommandBuilder draw, IAsyncResult result) { }

			public override void Invoke(ref MeshData rawMeshData, ref CommandBuilder draw) { }

		}

		public static readonly JobWireMeshDelegate JobWireMeshFunctionPointer; //Field offset: 0x0

		private static JobWireMesh() { }

		public JobWireMesh() { }

		[BurstCompile]
		[MonoPInvokeCallback(typeof(JobWireMeshDelegate))]
		private static void Execute(ref MeshData rawMeshData, ref CommandBuilder draw) { }

		[BurstCompile]
		[MonoPInvokeCallback(typeof(JobWireMeshDelegate))]
		public static void Execute$BurstManaged(ref MeshData rawMeshData, ref CommandBuilder draw) { }

	}

	private struct LineData
	{
		public float3 a; //Field offset: 0x0
		public float3 b; //Field offset: 0xC

	}

	private struct LineDataV3
	{
		public Vector3 a; //Field offset: 0x0
		public Vector3 b; //Field offset: 0xC

	}

	public struct LineInstanceData
	{
		public float3 start; //Field offset: 0x0
		public uint joinHintInstanceIndex; //Field offset: 0xC
		public float3 end; //Field offset: 0x10
		public float width; //Field offset: 0x1C
		public float4 color; //Field offset: 0x20

	}

	public struct LineWidthData
	{
		public float pixels; //Field offset: 0x0
		public bool automaticJoins; //Field offset: 0x4

	}

	private struct PersistData
	{
		public float endTime; //Field offset: 0x0

	}

	[BurstCompile]
	public struct PersistentFilterJob : IJob
	{
		[NativeDisableUnsafePtrRestriction]
		public UnsafeAppendBuffer* buffer; //Field offset: 0x0
		public float time; //Field offset: 0x8

		public override void Execute() { }

	}

	private struct PlaneData
	{
		public float3 center; //Field offset: 0x0
		public quaternion rotation; //Field offset: 0xC
		public float2 size; //Field offset: 0x1C

	}

	internal struct ScopeColor : IDisposable
	{
		internal UnsafeAppendBuffer* buffer; //Field offset: 0x0
		internal GCHandle gizmos; //Field offset: 0x8
		internal BitPackedMeta uniqueID; //Field offset: 0x10

		public override void Dispose() { }

	}

	internal struct ScopeEmpty : IDisposable
	{

		public override void Dispose() { }

	}

	internal struct ScopeLineWidth : IDisposable
	{
		internal UnsafeAppendBuffer* buffer; //Field offset: 0x0
		internal GCHandle gizmos; //Field offset: 0x8
		internal BitPackedMeta uniqueID; //Field offset: 0x10

		public override void Dispose() { }

	}

	internal struct ScopeMatrix : IDisposable
	{
		internal UnsafeAppendBuffer* buffer; //Field offset: 0x0
		internal GCHandle gizmos; //Field offset: 0x8
		internal BitPackedMeta uniqueID; //Field offset: 0x10

		public override void Dispose() { }

	}

	internal struct ScopePersist : IDisposable
	{
		internal UnsafeAppendBuffer* buffer; //Field offset: 0x0
		internal GCHandle gizmos; //Field offset: 0x8
		internal BitPackedMeta uniqueID; //Field offset: 0x10

		public override void Dispose() { }

	}

	private struct SphereData
	{
		public float3 center; //Field offset: 0x0
		public float radius; //Field offset: 0xC

	}

	[BurstCompile]
	public struct StreamSplitter : IJob
	{
		internal static readonly int PushCommands; //Field offset: 0x0
		internal static readonly int PopCommands; //Field offset: 0x4
		internal static readonly int MetaCommands; //Field offset: 0x8
		internal static readonly int DynamicCommands; //Field offset: 0xC
		internal static readonly int StaticCommands; //Field offset: 0x10
		public NativeArray<UnsafeAppendBuffer> inputBuffers; //Field offset: 0x0
		[NativeDisableUnsafePtrRestriction]
		public UnsafeAppendBuffer* staticBuffer; //Field offset: 0x10
		[NativeDisableUnsafePtrRestriction]
		public UnsafeAppendBuffer* dynamicBuffer; //Field offset: 0x18
		[NativeDisableUnsafePtrRestriction]
		public UnsafeAppendBuffer* persistentBuffer; //Field offset: 0x20

		private static StreamSplitter() { }

		public override void Execute() { }

	}

	private struct TextData
	{
		public float3 center; //Field offset: 0x0
		public LabelAlignment alignment; //Field offset: 0xC
		public float sizeInPixels; //Field offset: 0x1C
		public int numCharacters; //Field offset: 0x20

	}

	private struct TextData3D
	{
		public float3 center; //Field offset: 0x0
		public quaternion rotation; //Field offset: 0xC
		public LabelAlignment alignment; //Field offset: 0x1C
		public float size; //Field offset: 0x2C
		public int numCharacters; //Field offset: 0x30

	}

	private static readonly Matrix4x4 XZtoXYPlaneMatrix; //Field offset: 0x0
	private static readonly Matrix4x4 XZtoYZPlaneMatrix; //Field offset: 0x40
	private static readonly VertexAttributeDescriptor[] MeshLayout; //Field offset: 0x80
	private static readonly VertexAttributeDescriptor[] MeshLayoutText; //Field offset: 0x88
	private static readonly CustomSampler samplerConvert; //Field offset: 0x90
	private static readonly CustomSampler samplerLayout; //Field offset: 0x98
	private static readonly CustomSampler samplerUpdateVert; //Field offset: 0xA0
	private static readonly CustomSampler samplerUpdateInd; //Field offset: 0xA8
	private static readonly CustomSampler samplerSubmesh; //Field offset: 0xB0
	private static readonly CustomSampler samplerUpdateBuffer; //Field offset: 0xB8
	[NativeDisableUnsafePtrRestriction]
	private UnsafeAppendBuffer* buffer; //Field offset: 0x0
	private GCHandle gizmos; //Field offset: 0x8
	[NativeSetThreadIndex]
	private int threadIndex; //Field offset: 0x10
	private BitPackedMeta uniqueID; //Field offset: 0x14

	private int BufferSize
	{
		private get { } //Length: 7
		private set { } //Length: 7
	}

	public Camera[] cameraTargets
	{
		 get { } //Length: 297
		 set { } //Length: 416
	}

	private static CommandBuilder() { }

	internal CommandBuilder(DrawingData gizmos, Hasher hasher, RedrawScope frameRedrawScope, RedrawScope customRedrawScope, bool isGizmos, bool isBuiltInCommandBuilder, int sceneModeVersion) { }

	private void Add(T value) { }

	public void Arc(float3 center, float3 start, float3 end) { }

	public void Arc(float3 center, float3 start, float3 end, Color color) { }

	public void Arrow(float3 from, float3 to) { }

	public void Arrow(float3 from, float3 to, float3 up, float headSize) { }

	public void Arrow(float3 from, float3 to, Color color) { }

	public void Arrow(float3 from, float3 to, float3 up, float headSize, Color color) { }

	public void Arrowhead(float3 center, float3 direction, float radius) { }

	public void Arrowhead(float3 center, float3 direction, float3 up, float radius) { }

	public void Arrowhead(float3 center, float3 direction, float3 up, float radius, Color color) { }

	public void Arrowhead(float3 center, float3 direction, float radius, Color color) { }

	public void ArrowheadArc(float3 origin, float3 direction, float offset, float width, Color color) { }

	public void ArrowheadArc(float3 origin, float3 direction, float offset, Color color) { }

	public void ArrowheadArc(float3 origin, float3 direction, float offset, float width = 60) { }

	public void ArrowRelativeSizeHead(float3 from, float3 to, float3 up, float headFraction, Color color) { }

	public void ArrowRelativeSizeHead(float3 from, float3 to, float3 up, float headFraction) { }

	[BurstDiscard]
	private void AssertBufferExists() { }

	[BurstDiscard]
	private static void AssertNotRendering() { }

	private static Mesh AssignMeshData(DrawingData gizmos, Bounds bounds, UnsafeAppendBuffer vertices, UnsafeAppendBuffer triangles, VertexAttributeDescriptor[] layout) { }

	public void Bezier(float3 p0, float3 p1, float3 p2, float3 p3, Color color) { }

	public void Bezier(float3 p0, float3 p1, float3 p2, float3 p3) { }

	internal static JobHandle Build(DrawingData gizmos, MeshBuffers* buffers, Camera camera, JobHandle dependency) { }

	internal static void BuildMesh(DrawingData gizmos, List<MeshWithType> meshes, MeshBuffers* inputBuffers) { }

	private float3 calculateTangent(float3 normal) { }

	private static float2 CameraDepthToPixelSize(Camera camera) { }

	public void CatmullRom(float3 p0, float3 p1, float3 p2, float3 p3) { }

	public void CatmullRom(float3 p0, float3 p1, float3 p2, float3 p3, Color color) { }

	public void CatmullRom(List<Vector3> points, Color color) { }

	public void CatmullRom(List<Vector3> points) { }

	public void Circle(float3 center, float3 normal, float radius) { }

	public void Circle(float3 center, float3 normal, float radius, Color color) { }

	public void CircleXY(float3 center, float radius, float startAngle, float endAngle, Color color) { }

	public void CircleXY(float3 center, float radius, Color color) { }

	public void CircleXY(float3 center, float radius, float startAngle = 0, float endAngle = 6,2831855) { }

	public void CircleXZ(float3 center, float radius, Color color) { }

	public void CircleXZ(float3 center, float radius, float startAngle, float endAngle, Color color) { }

	public void CircleXZ(float3 center, float radius, float startAngle = 0, float endAngle = 6,2831855) { }

	private static NativeArray<T> ConvertExistingDataToNativeArray(UnsafeAppendBuffer data) { }

	public void Cross(float3 position, float size = 1) { }

	public void Cross(float3 position, Color color) { }

	public void Cross(float3 position, float size, Color color) { }

	public void CrossXY(float3 position, Color color) { }

	public void CrossXY(float3 position, float size, Color color) { }

	public void CrossXY(float3 position, float size = 1) { }

	public void CrossXZ(float3 position, float size, Color color) { }

	public void CrossXZ(float3 position, Color color) { }

	public void CrossXZ(float3 position, float size = 1) { }

	public void DiscardAndDispose() { }

	internal void DiscardAndDisposeInternal() { }

	public override void Dispose() { }

	public void DisposeAfter(JobHandle dependency) { }

	internal void DisposeInternal() { }

	public static float3 EvaluateCubicBezier(float3 p0, float3 p1, float3 p2, float3 p3, float t) { }

	private int get_BufferSize() { }

	public Camera[] get_cameraTargets() { }

	private static int GetSize(UnsafeAppendBuffer buffer) { }

	public static void Initialize$JobWireMesh_Execute_000000EC$BurstDirectCall() { }

	[BurstDiscard]
	public ScopeMatrix InLocalSpace(Transform transform) { }

	[BurstDiscard]
	public ScopeMatrix InScreenSpace(Camera camera) { }

	public void Label2D(float3 position, ref FixedString128Bytes text, float sizeInPixels, LabelAlignment alignment) { }

	public void Label2D(float3 position, ref FixedString64Bytes text, float sizeInPixels, Color color) { }

	public void Label2D(float3 position, ref FixedString32Bytes text, Color color) { }

	public void Label2D(float3 position, ref FixedString32Bytes text, float sizeInPixels, Color color) { }

	public void Label2D(float3 position, string text, float sizeInPixels, LabelAlignment alignment, Color color) { }

	public void Label2D(float3 position, string text, Color color) { }

	public void Label2D(float3 position, string text, float sizeInPixels, Color color) { }

	public void Label2D(float3 position, string text, float sizeInPixels = 14) { }

	public void Label2D(float3 position, ref FixedString32Bytes text, float sizeInPixels = 14) { }

	public void Label2D(float3 position, ref FixedString64Bytes text, Color color) { }

	public void Label2D(float3 position, ref FixedString64Bytes text, float sizeInPixels = 14) { }

	public void Label2D(float3 position, ref FixedString128Bytes text, float sizeInPixels = 14) { }

	public void Label2D(float3 position, ref FixedString512Bytes text, float sizeInPixels = 14) { }

	public void Label2D(float3 position, ref FixedString64Bytes text, float sizeInPixels, LabelAlignment alignment) { }

	public void Label2D(float3 position, ref FixedString512Bytes text, float sizeInPixels, LabelAlignment alignment) { }

	internal void Label2D(float3 position, Byte* text, int byteCount, float sizeInPixels, LabelAlignment alignment) { }

	public void Label2D(float3 position, string text, float sizeInPixels, LabelAlignment alignment) { }

	public void Label2D(float3 position, ref FixedString128Bytes text, float sizeInPixels, Color color) { }

	public void Label2D(float3 position, ref FixedString32Bytes text, float sizeInPixels, LabelAlignment alignment) { }

	public void Label2D(float3 position, ref FixedString128Bytes text, Color color) { }

	public void Label2D(float3 position, ref FixedString512Bytes text, float sizeInPixels, Color color) { }

	public void Label2D(float3 position, ref FixedString512Bytes text, Color color) { }

	public void Label2D(float3 position, ref FixedString32Bytes text, float sizeInPixels, LabelAlignment alignment, Color color) { }

	public void Label2D(float3 position, ref FixedString64Bytes text, float sizeInPixels, LabelAlignment alignment, Color color) { }

	public void Label2D(float3 position, ref FixedString128Bytes text, float sizeInPixels, LabelAlignment alignment, Color color) { }

	public void Label2D(float3 position, ref FixedString512Bytes text, float sizeInPixels, LabelAlignment alignment, Color color) { }

	public void Label3D(float3 position, quaternion rotation, ref FixedString64Bytes text, float size, LabelAlignment alignment) { }

	public void Label3D(float3 position, quaternion rotation, ref FixedString32Bytes text, float size, LabelAlignment alignment) { }

	public void Label3D(float3 position, quaternion rotation, ref FixedString512Bytes text, float size) { }

	public void Label3D(float3 position, quaternion rotation, ref FixedString32Bytes text, float size, Color color) { }

	public void Label3D(float3 position, quaternion rotation, ref FixedString64Bytes text, float size, Color color) { }

	public void Label3D(float3 position, quaternion rotation, ref FixedString128Bytes text, float size, Color color) { }

	public void Label3D(float3 position, quaternion rotation, ref FixedString128Bytes text, float size, LabelAlignment alignment, Color color) { }

	public void Label3D(float3 position, quaternion rotation, ref FixedString512Bytes text, float size, Color color) { }

	public void Label3D(float3 position, quaternion rotation, string text, float size, LabelAlignment alignment) { }

	public void Label3D(float3 position, quaternion rotation, ref FixedString32Bytes text, float size, LabelAlignment alignment, Color color) { }

	public void Label3D(float3 position, quaternion rotation, ref FixedString64Bytes text, float size, LabelAlignment alignment, Color color) { }

	public void Label3D(float3 position, quaternion rotation, ref FixedString32Bytes text, float size) { }

	public void Label3D(float3 position, quaternion rotation, ref FixedString512Bytes text, float size, LabelAlignment alignment, Color color) { }

	public void Label3D(float3 position, quaternion rotation, string text, float size) { }

	internal void Label3D(float3 position, quaternion rotation, Byte* text, int byteCount, float size, LabelAlignment alignment) { }

	public void Label3D(float3 position, quaternion rotation, ref FixedString512Bytes text, float size, LabelAlignment alignment) { }

	public void Label3D(float3 position, quaternion rotation, ref FixedString64Bytes text, float size) { }

	public void Label3D(float3 position, quaternion rotation, string text, float size, Color color) { }

	public void Label3D(float3 position, quaternion rotation, string text, float size, LabelAlignment alignment, Color color) { }

	public void Label3D(float3 position, quaternion rotation, ref FixedString128Bytes text, float size, LabelAlignment alignment) { }

	public void Label3D(float3 position, quaternion rotation, ref FixedString128Bytes text, float size) { }

	public void Line(Vector3 a, Vector3 b, Color color) { }

	public void Line(Vector3 a, Vector3 b) { }

	public void Line(float3 a, float3 b) { }

	public void Line(float3 a, float3 b, Color color) { }

	public void PlaneWithNormal(float3 center, quaternion rotation, float2 size) { }

	public void PlaneWithNormal(float3 center, float3 normal, float2 size) { }

	public void PlaneWithNormal(float3 center, float3 normal, float2 size, Color color) { }

	public void PlaneWithNormal(float3 center, quaternion rotation, float2 size, Color color) { }

	public void Polyline(NativeArray<float3> points, bool cycle = false) { }

	[BurstDiscard]
	public void Polyline(float3[] points, bool cycle = false) { }

	[BurstDiscard]
	public void Polyline(Vector3[] points, bool cycle = false) { }

	[BurstDiscard]
	public void Polyline(List<Vector3> points, bool cycle = false) { }

	[BurstDiscard]
	public void Polyline(List<Vector3> points, bool cycle, Color color) { }

	[BurstDiscard]
	public void Polyline(List<Vector3> points, Color color) { }

	[BurstDiscard]
	public void Polyline(Vector3[] points, bool cycle, Color color) { }

	[BurstDiscard]
	public void Polyline(Vector3[] points, Color color) { }

	[BurstDiscard]
	public void Polyline(float3[] points, bool cycle, Color color) { }

	[BurstDiscard]
	public void Polyline(float3[] points, Color color) { }

	public void Polyline(NativeArray<float3> points, bool cycle, Color color) { }

	public void Polyline(NativeArray<float3> points, Color color) { }

	public void PopColor() { }

	public void PopDuration() { }

	public void PopLineWidth() { }

	public void PopMatrix() { }

	[Obsolete("Renamed to PopDuration for consistency")]
	public void PopPersist() { }

	public void Preallocate(int size) { }

	public void PushColor(Color color) { }

	public void PushDuration(float duration) { }

	public void PushLineWidth(float pixels, bool automaticJoins = true) { }

	public void PushMatrix(Matrix4x4 matrix) { }

	[Obsolete("Renamed to PushDuration for consistency")]
	public void PushPersist(float duration) { }

	public void PushSetMatrix(Matrix4x4 matrix) { }

	public void Ray(Ray ray, float length, Color color) { }

	public void Ray(float3 origin, float3 direction, Color color) { }

	public void Ray(Ray ray, float length) { }

	public void Ray(float3 origin, float3 direction) { }

	private void Reserve() { }

	private void Reserve() { }

	private void Reserve(int additionalSpace) { }

	private void Reserve() { }

	private void set_BufferSize(int value) { }

	public void set_cameraTargets(Camera[] value) { }

	public void SolidArc(float3 center, float3 start, float3 end, Color color) { }

	public void SolidArc(float3 center, float3 start, float3 end) { }

	public void SolidBox(float3 center, quaternion rotation, float3 size) { }

	public void SolidBox(Bounds bounds) { }

	public void SolidBox(float3 center, float3 size) { }

	public void SolidBox(float3 center, float3 size, Color color) { }

	public void SolidBox(Bounds bounds, Color color) { }

	public void SolidBox(float3 center, quaternion rotation, float3 size, Color color) { }

	public void SolidCircle(float3 center, float3 normal, float radius, Color color) { }

	public void SolidCircle(float3 center, float3 normal, float radius) { }

	public void SolidCircleXY(float3 center, float radius, Color color) { }

	public void SolidCircleXY(float3 center, float radius, float startAngle, float endAngle, Color color) { }

	public void SolidCircleXY(float3 center, float radius, float startAngle = 0, float endAngle = 6,2831855) { }

	public void SolidCircleXZ(float3 center, float radius, float startAngle = 0, float endAngle = 6,2831855) { }

	public void SolidCircleXZ(float3 center, float radius, float startAngle, float endAngle, Color color) { }

	public void SolidCircleXZ(float3 center, float radius, Color color) { }

	[BurstDiscard]
	public void SolidMesh(Vector3[] vertices, Int32[] triangles, Color[] colors, int vertexCount, int indexCount) { }

	public void SolidMesh(Mesh mesh, Color color) { }

	public void SolidMesh(Mesh mesh) { }

	[BurstDiscard]
	public void SolidMesh(List<Vector3> vertices, List<Int32> triangles, List<Color> colors) { }

	private void SolidMeshInternal(Mesh mesh, bool temporary) { }

	private void SolidMeshInternal(Mesh mesh, bool temporary, Color color) { }

	public void SolidPlane(float3 center, float3 normal, float2 size, Color color) { }

	public void SolidPlane(float3 center, float3 normal, float2 size) { }

	public void SolidPlane(float3 center, quaternion rotation, float2 size) { }

	public void SolidPlane(float3 center, quaternion rotation, float2 size, Color color) { }

	public void SolidRectangle(Rect rect) { }

	public void SolidRectangle(Rect rect, Color color) { }

	public void SphereOutline(float3 center, float radius) { }

	public void SphereOutline(float3 center, float radius, Color color) { }

	public void WireBox(Bounds bounds) { }

	public void WireBox(float3 center, quaternion rotation, float3 size) { }

	public void WireBox(float3 center, float3 size) { }

	public void WireBox(float3 center, float3 size, Color color) { }

	public void WireBox(float3 center, quaternion rotation, float3 size, Color color) { }

	public void WireBox(Bounds bounds, Color color) { }

	public void WireCapsule(float3 start, float3 end, float radius, Color color) { }

	public void WireCapsule(float3 position, float3 direction, float length, float radius, Color color) { }

	public void WireCapsule(float3 start, float3 end, float radius) { }

	public void WireCapsule(float3 position, float3 direction, float length, float radius) { }

	public void WireCylinder(float3 bottom, float3 top, float radius) { }

	public void WireCylinder(float3 bottom, float3 top, float radius, Color color) { }

	public void WireCylinder(float3 position, float3 up, float height, float radius, Color color) { }

	public void WireCylinder(float3 position, float3 up, float height, float radius) { }

	public void WireGrid(float3 center, quaternion rotation, int2 cells, float2 totalSize) { }

	public void WireGrid(float3 center, quaternion rotation, int2 cells, float2 totalSize, Color color) { }

	public void WireHexagon(float3 center, quaternion rotation, float radius, Color color) { }

	public void WireHexagon(float3 center, quaternion rotation, float radius) { }

	public void WireMesh(Mesh mesh) { }

	public void WireMesh(Mesh mesh, Color color) { }

	public void WirePentagon(float3 center, quaternion rotation, float radius, Color color) { }

	public void WirePentagon(float3 center, quaternion rotation, float radius) { }

	public void WirePlane(float3 center, quaternion rotation, float2 size) { }

	public void WirePlane(float3 center, float3 normal, float2 size) { }

	public void WirePlane(float3 center, quaternion rotation, float2 size, Color color) { }

	public void WirePlane(float3 center, float3 normal, float2 size, Color color) { }

	public void WirePolygon(float3 center, int vertices, quaternion rotation, float radius, Color color) { }

	public void WirePolygon(float3 center, int vertices, quaternion rotation, float radius) { }

	public void WireRectangle(Rect rect, Color color) { }

	public void WireRectangle(Rect rect) { }

	public void WireRectangle(float3 center, quaternion rotation, float2 size, Color color) { }

	public void WireRectangle(float3 center, quaternion rotation, float2 size) { }

	public void WireRectangleXZ(float3 center, float2 size) { }

	public void WireRectangleXZ(float3 center, float2 size, Color color) { }

	public void WireSphere(float3 position, float radius) { }

	public void WireSphere(float3 position, float radius, Color color) { }

	public void WireTriangle(float3 a, float3 b, float3 c) { }

	public void WireTriangle(float3 center, quaternion rotation, float radius) { }

	public void WireTriangle(float3 a, float3 b, float3 c, Color color) { }

	public void WireTriangle(float3 center, quaternion rotation, float radius, Color color) { }

	[BurstDiscard]
	public ScopeColor WithColor(Color color) { }

	[BurstDiscard]
	public ScopePersist WithDuration(float duration) { }

	[BurstDiscard]
	public ScopeLineWidth WithLineWidth(float pixels, bool automaticJoins = true) { }

	[BurstDiscard]
	public ScopeMatrix WithMatrix(Matrix4x4 matrix) { }

}

