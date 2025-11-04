namespace UnityEngine.Rendering.HighDefinition;

[AddComponentMenu("Rendering/HDRP Decal Projector")]
[ExecuteAlways]
public class DecalProjector : MonoBehaviour, IVersionable<Version>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal void <.cctor>b__83_0(DecalProjector decal) { }

		internal void <.cctor>b__83_1(DecalProjector decal) { }

	}

	public struct CachedDecalData
	{
		public float drawDistance; //Field offset: 0x0
		public float fadeScale; //Field offset: 0x4
		public float startAngleFade; //Field offset: 0x8
		public float endAngleFade; //Field offset: 0xC
		public Vector4 uvScaleBias; //Field offset: 0x10
		public bool affectsTransparency; //Field offset: 0x20
		public int layerMask; //Field offset: 0x24
		public ulong sceneLayerMask; //Field offset: 0x28
		public float fadeFactor; //Field offset: 0x30
		public DecalLayerEnum decalLayerMask; //Field offset: 0x34

	}

	private enum Version
	{
		Initial = 0,
		UseZProjectionAxisAndScaleIndependance = 1,
		FixPivotPosition = 2,
	}

	private static readonly MigrationDescription<Version, DecalProjector> k_Migration; //Field offset: 0x0
	[SerializeField]
	private Material m_Material; //Field offset: 0x20
	[SerializeField]
	private float m_DrawDistance; //Field offset: 0x28
	[Range(0, 1)]
	[SerializeField]
	private float m_FadeScale; //Field offset: 0x2C
	[Range(0, 180)]
	[SerializeField]
	private float m_StartAngleFade; //Field offset: 0x30
	[Range(0, 180)]
	[SerializeField]
	private float m_EndAngleFade; //Field offset: 0x34
	[SerializeField]
	private Vector2 m_UVScale; //Field offset: 0x38
	[SerializeField]
	private Vector2 m_UVBias; //Field offset: 0x40
	[SerializeField]
	private bool m_AffectsTransparency; //Field offset: 0x48
	[SerializeField]
	private DecalLayerEnum m_DecalLayerMask; //Field offset: 0x4C
	[SerializeField]
	private DecalScaleMode m_ScaleMode; //Field offset: 0x50
	[SerializeField]
	internal Vector3 m_Offset; //Field offset: 0x54
	[SerializeField]
	internal Vector3 m_Size; //Field offset: 0x60
	[Range(0, 1)]
	[SerializeField]
	private float m_FadeFactor; //Field offset: 0x6C
	private Material m_OldMaterial; //Field offset: 0x70
	private DecalHandle m_Handle; //Field offset: 0x78
	[CompilerGenerated]
	private Action OnMaterialChange; //Field offset: 0x80
	[SerializeField]
	private Version m_Version; //Field offset: 0x88

	public event Action OnMaterialChange
	{
		[CompilerGenerated]
		 add { } //Length: 235
		[CompilerGenerated]
		 remove { } //Length: 235
	}

	public bool affectsTransparency
	{
		 get { } //Length: 5
		 set { } //Length: 10
	}

	public DecalLayerEnum decalLayerMask
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public float drawDistance
	{
		 get { } //Length: 6
		 set { } //Length: 21
	}

	internal Vector3 effectiveScale
	{
		internal get { } //Length: 283
	}

	public float endAngleFade
	{
		 get { } //Length: 6
		 set { } //Length: 38
	}

	public float fadeFactor
	{
		 get { } //Length: 6
		 set { } //Length: 51
	}

	public float fadeScale
	{
		 get { } //Length: 6
		 set { } //Length: 51
	}

	internal DecalHandle Handle
	{
		internal get { } //Length: 5
		internal set { } //Length: 82
	}

	public Material material
	{
		 get { } //Length: 5
		 set { } //Length: 91
	}

	public Vector3 pivot
	{
		 get { } //Length: 19
		 set { } //Length: 22
	}

	internal Vector3 position
	{
		internal get { } //Length: 204
	}

	public DecalScaleMode scaleMode
	{
		 get { } //Length: 4
		 set { } //Length: 10
	}

	public Vector3 size
	{
		 get { } //Length: 19
		 set { } //Length: 22
	}

	public float startAngleFade
	{
		 get { } //Length: 6
		 set { } //Length: 51
	}

	private override Version UnityEngine.Rendering.HighDefinition.IVersionable<UnityEngine.Rendering.HighDefinition.DecalProjector.Version>.version
	{
		private get { } //Length: 7
		private set { } //Length: 7
	}

	public Vector2 uvBias
	{
		 get { } //Length: 19
		 set { } //Length: 11
	}

	public Vector2 uvScale
	{
		 get { } //Length: 19
		 set { } //Length: 11
	}

	internal Vector4 uvScaleBias
	{
		internal get { } //Length: 27
	}

	private static DecalProjector() { }

	public DecalProjector() { }

	[CompilerGenerated]
	public void add_OnMaterialChange(Action value) { }

	private void Awake() { }

	public bool get_affectsTransparency() { }

	public DecalLayerEnum get_decalLayerMask() { }

	public float get_drawDistance() { }

	internal Vector3 get_effectiveScale() { }

	public float get_endAngleFade() { }

	public float get_fadeFactor() { }

	public float get_fadeScale() { }

	internal DecalHandle get_Handle() { }

	public Material get_material() { }

	public Vector3 get_pivot() { }

	internal Vector3 get_position() { }

	public DecalScaleMode get_scaleMode() { }

	public Vector3 get_size() { }

	public float get_startAngleFade() { }

	public Vector2 get_uvBias() { }

	public Vector2 get_uvScale() { }

	internal Vector4 get_uvScaleBias() { }

	internal CachedDecalData GetCachedDecalData() { }

	private void InitMaterial() { }

	public bool IsValid() { }

	private void OnDisable() { }

	private void OnEnable() { }

	internal void OnValidate() { }

	[CompilerGenerated]
	public void remove_OnMaterialChange(Action value) { }

	private void Reset() { }

	public void ResizeAroundPivot(Vector3 newSize) { }

	public void set_affectsTransparency(bool value) { }

	public void set_decalLayerMask(DecalLayerEnum value) { }

	public void set_drawDistance(float value) { }

	public void set_endAngleFade(float value) { }

	public void set_fadeFactor(float value) { }

	public void set_fadeScale(float value) { }

	internal void set_Handle(DecalHandle value) { }

	public void set_material(Material value) { }

	public void set_pivot(Vector3 value) { }

	public void set_scaleMode(DecalScaleMode value) { }

	public void set_size(Vector3 value) { }

	public void set_startAngleFade(float value) { }

	public void set_uvBias(Vector2 value) { }

	public void set_uvScale(Vector2 value) { }

	private override Version UnityEngine.Rendering.HighDefinition.IVersionable<UnityEngine.Rendering.HighDefinition.DecalProjector.Version>.get_version() { }

	private override void UnityEngine.Rendering.HighDefinition.IVersionable<UnityEngine.Rendering.HighDefinition.DecalProjector.Version>.set_version(Version value) { }

}

