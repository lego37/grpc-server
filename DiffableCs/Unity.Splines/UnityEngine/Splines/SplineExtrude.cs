namespace UnityEngine.Splines;

[AddComponentMenu("Splines/Spline Extrude")]
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class SplineExtrude : MonoBehaviour
{
	internal static readonly string k_EmptyContainerError; //Field offset: 0x0
	internal static readonly string k_EmptyMeshFilterError; //Field offset: 0x8
	[SerializeField]
	[Tooltip("The Spline to extrude.")]
	private SplineContainer m_Container; //Field offset: 0x20
	[SerializeField]
	[Tooltip("Enable to regenerate the extruded mesh when the target Spline is modified. Disable this option if the Spline will not be modified at runtime.")]
	private bool m_RebuildOnSplineChange; //Field offset: 0x28
	[SerializeField]
	[Tooltip("The maximum number of times per-second that the mesh will be rebuilt.")]
	private int m_RebuildFrequency; //Field offset: 0x2C
	[SerializeField]
	[Tooltip("Automatically update any Mesh, Box, or Sphere collider components when the mesh is extruded.")]
	private bool m_UpdateColliders; //Field offset: 0x30
	[SerializeField]
	[Tooltip("The number of sides that comprise the radius of the mesh.")]
	private int m_Sides; //Field offset: 0x34
	[SerializeField]
	[Tooltip("The number of edge loops that comprise the length of one unit of the mesh. The total number of sections is equal to \"Spline.GetLength() * segmentsPerUnit\".")]
	private float m_SegmentsPerUnit; //Field offset: 0x38
	[SerializeField]
	[Tooltip("Indicates if the start and end of the mesh are filled. When the Spline is closed this setting is ignored.")]
	private bool m_Capped; //Field offset: 0x3C
	[SerializeField]
	[Tooltip("The radius of the extruded mesh.")]
	private float m_Radius; //Field offset: 0x40
	[SerializeField]
	[Tooltip("The section of the Spline to extrude.")]
	private Vector2 m_Range; //Field offset: 0x44
	private Mesh m_Mesh; //Field offset: 0x50
	private bool m_RebuildRequested; //Field offset: 0x58
	private float m_NextScheduledRebuild; //Field offset: 0x5C

	[Obsolete("Use Capped instead.", False)]
	public bool capped
	{
		 get { } //Length: 5
	}

	public bool Capped
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	[Obsolete("Use Container instead.", False)]
	public SplineContainer container
	{
		 get { } //Length: 5
	}

	public SplineContainer Container
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[Obsolete("Use Radius instead.", False)]
	public float radius
	{
		 get { } //Length: 6
	}

	public float Radius
	{
		 get { } //Length: 6
		 set { } //Length: 16
	}

	[Obsolete("Use Range instead.", False)]
	public Vector2 range
	{
		 get { } //Length: 19
	}

	public Vector2 Range
	{
		 get { } //Length: 19
		 set { } //Length: 37
	}

	[Obsolete("Use RebuildFrequency instead.", False)]
	public int rebuildFrequency
	{
		 get { } //Length: 4
	}

	public int RebuildFrequency
	{
		 get { } //Length: 4
		 set { } //Length: 16
	}

	[Obsolete("Use RebuildOnSplineChange instead.", False)]
	public bool rebuildOnSplineChange
	{
		 get { } //Length: 5
	}

	public bool RebuildOnSplineChange
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	[Obsolete("Use SegmentsPerUnit instead.", False)]
	public float segmentsPerUnit
	{
		 get { } //Length: 6
	}

	public float SegmentsPerUnit
	{
		 get { } //Length: 6
		 set { } //Length: 16
	}

	[Obsolete("Use Sides instead.", False)]
	public int sides
	{
		 get { } //Length: 4
	}

	public int Sides
	{
		 get { } //Length: 4
		 set { } //Length: 16
	}

	[Obsolete("Use Spline instead.", False)]
	public Spline spline
	{
		 get { } //Length: 62
	}

	public Spline Spline
	{
		 get { } //Length: 62
	}

	public IReadOnlyList<Spline> Splines
	{
		 get { } //Length: 19
	}

	private static SplineExtrude() { }

	public SplineExtrude() { }

	internal Mesh CreateMeshAsset() { }

	public bool get_capped() { }

	public bool get_Capped() { }

	public SplineContainer get_container() { }

	public SplineContainer get_Container() { }

	public float get_radius() { }

	public float get_Radius() { }

	public Vector2 get_range() { }

	public Vector2 get_Range() { }

	public int get_rebuildFrequency() { }

	public int get_RebuildFrequency() { }

	public bool get_rebuildOnSplineChange() { }

	public bool get_RebuildOnSplineChange() { }

	public float get_segmentsPerUnit() { }

	public float get_SegmentsPerUnit() { }

	public int get_sides() { }

	public int get_Sides() { }

	public Spline get_spline() { }

	public Spline get_Spline() { }

	public IReadOnlyList<Spline> get_Splines() { }

	private bool IsNullOrEmptyContainer() { }

	private bool IsNullOrEmptyMeshFilter() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void OnSplineChanged(Spline spline, int knotIndex, SplineModification modificationType) { }

	public void Rebuild() { }

	internal void Reset() { }

	public void set_Capped(bool value) { }

	public void set_Container(SplineContainer value) { }

	public void set_Radius(float value) { }

	public void set_Range(Vector2 value) { }

	public void set_RebuildFrequency(int value) { }

	public void set_RebuildOnSplineChange(bool value) { }

	public void set_SegmentsPerUnit(float value) { }

	public void set_Sides(int value) { }

	private void Start() { }

	private void Update() { }

}

