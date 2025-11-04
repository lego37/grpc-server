namespace UnityEngine.Splines;

public static class SplineMesh
{
	internal interface ISplineVertexData
	{

		public Vector3 normal
		{
			 get { } //Length: 0
			 set { } //Length: 0
		}

		public Vector3 position
		{
			 get { } //Length: 0
			 set { } //Length: 0
		}

		public Vector2 texture
		{
			 get { } //Length: 0
			 set { } //Length: 0
		}

		public Vector3 get_normal() { }

		public Vector3 get_position() { }

		public Vector2 get_texture() { }

		public void set_normal(Vector3 value) { }

		public void set_position(Vector3 value) { }

		public void set_texture(Vector2 value) { }

	}

	private struct Settings
	{
		[CompilerGenerated]
		private int <sides>k__BackingField; //Field offset: 0x0
		[CompilerGenerated]
		private int <segments>k__BackingField; //Field offset: 0x4
		[CompilerGenerated]
		private bool <capped>k__BackingField; //Field offset: 0x8
		[CompilerGenerated]
		private bool <closed>k__BackingField; //Field offset: 0x9
		[CompilerGenerated]
		private float2 <range>k__BackingField; //Field offset: 0xC
		[CompilerGenerated]
		private float <radius>k__BackingField; //Field offset: 0x14

		public private bool capped
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 5
			[CompilerGenerated]
			private set { } //Length: 4
		}

		public private bool closed
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 5
			[CompilerGenerated]
			private set { } //Length: 4
		}

		public private float radius
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 6
			[CompilerGenerated]
			private set { } //Length: 6
		}

		public private float2 range
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 19
			[CompilerGenerated]
			private set { } //Length: 5
		}

		public private int segments
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 4
			[CompilerGenerated]
			private set { } //Length: 4
		}

		public private int sides
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 3
			[CompilerGenerated]
			private set { } //Length: 3
		}

		public Settings(int sides, int segments, bool capped, bool closed, float2 range, float radius) { }

		[CompilerGenerated]
		[IsReadOnly]
		public bool get_capped() { }

		[CompilerGenerated]
		[IsReadOnly]
		public bool get_closed() { }

		[CompilerGenerated]
		[IsReadOnly]
		public float get_radius() { }

		[CompilerGenerated]
		[IsReadOnly]
		public float2 get_range() { }

		[CompilerGenerated]
		[IsReadOnly]
		public int get_segments() { }

		[CompilerGenerated]
		[IsReadOnly]
		public int get_sides() { }

		[CompilerGenerated]
		private void set_capped(bool value) { }

		[CompilerGenerated]
		private void set_closed(bool value) { }

		[CompilerGenerated]
		private void set_radius(float value) { }

		[CompilerGenerated]
		private void set_range(float2 value) { }

		[CompilerGenerated]
		private void set_segments(int value) { }

		[CompilerGenerated]
		private void set_sides(int value) { }

	}

	private struct VertexData : ISplineVertexData
	{
		[CompilerGenerated]
		private Vector3 <position>k__BackingField; //Field offset: 0x0
		[CompilerGenerated]
		private Vector3 <normal>k__BackingField; //Field offset: 0xC
		[CompilerGenerated]
		private Vector2 <texture>k__BackingField; //Field offset: 0x18

		public override Vector3 normal
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 19
			[CompilerGenerated]
			 set { } //Length: 16
		}

		public override Vector3 position
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 18
			[CompilerGenerated]
			 set { } //Length: 15
		}

		public override Vector2 texture
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 19
			[CompilerGenerated]
			 set { } //Length: 5
		}

		[CompilerGenerated]
		[IsReadOnly]
		public override Vector3 get_normal() { }

		[CompilerGenerated]
		[IsReadOnly]
		public override Vector3 get_position() { }

		[CompilerGenerated]
		[IsReadOnly]
		public override Vector2 get_texture() { }

		[CompilerGenerated]
		public override void set_normal(Vector3 value) { }

		[CompilerGenerated]
		public override void set_position(Vector3 value) { }

		[CompilerGenerated]
		public override void set_texture(Vector2 value) { }

	}

	private const float k_RadiusMin = 1E-05; //Field offset: 0x0
	private const float k_RadiusMax = 10000; //Field offset: 0x0
	private const int k_SidesMin = 3; //Field offset: 0x0
	private const int k_SidesMax = 2084; //Field offset: 0x0
	private const int k_SegmentsMin = 2; //Field offset: 0x0
	private const int k_SegmentsMax = 4096; //Field offset: 0x0
	private static readonly VertexAttributeDescriptor[] k_PipeVertexAttribs; //Field offset: 0x0

	private static SplineMesh() { }

	public static void Extrude(T spline, Mesh mesh, float radius, int sides, int segments, bool capped = true) { }

	public static void Extrude(T spline, Mesh mesh, float radius, int sides, int segments, bool capped, float2 range) { }

	public static void Extrude(IReadOnlyList<T> splines, Mesh mesh, float radius, int sides, float segmentsPerUnit, bool capped, float2 range) { }

	public static void Extrude(TSplineType spline, NativeArray<TVertexType> vertices, NativeArray<TIndexType> indices, float radius, int sides, int segments, bool capped, float2 range) { }

	private static void Extrude(TSplineType spline, NativeArray<TVertexType> vertices, NativeArray<TIndexType> indices, Settings settings, int vertexArrayOffset = 0, int indicesArrayOffset = 0) { }

	private static void ExtrudeRing(T spline, float t, NativeArray<K> data, int start, int count, float radius) { }

	public static void GetVertexAndIndexCount(int sides, int segments, bool capped, bool closed, Vector2 range, out int vertexCount, out int indexCount) { }

	private static void GetVertexAndIndexCount(Settings settings, out int vertexCount, out int indexCount) { }

	private static void WindTris(NativeArray<UInt16> indices, Settings settings, int vertexArrayOffset = 0, int indexArrayOffset = 0) { }

	private static void WindTris(NativeArray<UInt32> indices, Settings settings, int vertexArrayOffset = 0, int indexArrayOffset = 0) { }

}

