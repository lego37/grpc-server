namespace MagicaCloth2;

public class ClothSerializeData : IDataValidate, IValid, ITransform
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Transform, Boolean> <>9__34_0; //Field offset: 0x8
		public static Func<Renderer, Boolean> <>9__34_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool <IsValid>b__34_0(Transform x) { }

		internal bool <IsValid>b__34_1(Renderer x) { }

	}

	internal enum PaintMode
	{
		Manual = 0,
		Texture_Fixed_Move = 1,
		Texture_Fixed_Move_Limit = 2,
	}

	private class TempBuffer
	{
		private ClothType clothType; //Field offset: 0x10
		private List<Renderer> sourceRenderers; //Field offset: 0x18
		private PaintMode paintMode; //Field offset: 0x20
		private List<Texture2D> paintMaps; //Field offset: 0x28
		private List<Transform> rootBones; //Field offset: 0x30
		private BoneConnectionMode connectionMode; //Field offset: 0x38
		private float rotationalInterpolation; //Field offset: 0x3C
		private float rootRotation; //Field offset: 0x40
		private ClothUpdateMode updateMode; //Field offset: 0x44
		private float animationPoseRatio; //Field offset: 0x48
		private ReductionSettings reductionSetting; //Field offset: 0x50
		private CustomSkinningSettings customSkinningSetting; //Field offset: 0x58
		private NormalAlignmentSettings normalAlignmentSetting; //Field offset: 0x60
		private ClothNormalAxis normalAxis; //Field offset: 0x68
		private List<ColliderComponent> colliderList; //Field offset: 0x70
		private MagicaCloth synchronization; //Field offset: 0x78
		private float stablizationTimeAfterReset; //Field offset: 0x80
		private float blendWeight; //Field offset: 0x84
		private CameraCullingMode cullingMode; //Field offset: 0x88
		private CameraCullingMethod cullingMethod; //Field offset: 0x8C
		private List<Renderer> cullingRenderers; //Field offset: 0x90

		internal TempBuffer(ClothSerializeData sdata) { }

		internal void Pop(ClothSerializeData sdata) { }

		internal void Push(ClothSerializeData sdata) { }

	}

	public ClothType clothType; //Field offset: 0x10
	public List<Renderer> sourceRenderers; //Field offset: 0x18
	public PaintMode paintMode; //Field offset: 0x20
	public List<Texture2D> paintMaps; //Field offset: 0x28
	public List<Transform> rootBones; //Field offset: 0x30
	public BoneConnectionMode connectionMode; //Field offset: 0x38
	[Range(0, 1)]
	public float rotationalInterpolation; //Field offset: 0x3C
	[Range(0, 1)]
	public float rootRotation; //Field offset: 0x40
	public ClothUpdateMode updateMode; //Field offset: 0x44
	[Range(0, 1)]
	public float animationPoseRatio; //Field offset: 0x48
	public ReductionSettings reductionSetting; //Field offset: 0x50
	public CustomSkinningSettings customSkinningSetting; //Field offset: 0x58
	public NormalAlignmentSettings normalAlignmentSetting; //Field offset: 0x60
	public CullingSettings cullingSettings; //Field offset: 0x68
	public ClothNormalAxis normalAxis; //Field offset: 0x70
	[Range(0, 10)]
	public float gravity; //Field offset: 0x74
	public float3 gravityDirection; //Field offset: 0x78
	[Range(0, 1)]
	public float gravityFalloff; //Field offset: 0x84
	[Range(0, 1)]
	public float stablizationTimeAfterReset; //Field offset: 0x88
	public float blendWeight; //Field offset: 0x8C
	public CurveSerializeData damping; //Field offset: 0x90
	public CurveSerializeData radius; //Field offset: 0x98
	public SerializeData inertiaConstraint; //Field offset: 0xA0
	public SerializeData tetherConstraint; //Field offset: 0xA8
	public SerializeData distanceConstraint; //Field offset: 0xB0
	public SerializeData triangleBendingConstraint; //Field offset: 0xB8
	public RestorationSerializeData angleRestorationConstraint; //Field offset: 0xC0
	public LimitSerializeData angleLimitConstraint; //Field offset: 0xC8
	public SerializeData motionConstraint; //Field offset: 0xD0
	public SerializeData colliderCollisionConstraint; //Field offset: 0xD8
	public SerializeData selfCollisionConstraint; //Field offset: 0xE0
	public WindSettings wind; //Field offset: 0xE8

	public ClothSerializeData() { }

	public override void DataValidate() { }

	public string ExportJson() { }

	public ClothParameters GetClothParameters() { }

	public virtual int GetHashCode() { }

	public override void GetUsedTransform(HashSet<Transform> transformSet) { }

	public void Import(ClothSerializeData sdata, bool deepCopy = false) { }

	public void Import(MagicaCloth src, bool deepCopy = false) { }

	public bool ImportJson(string json) { }

	public override bool IsValid() { }

	public override void ReplaceTransform(Dictionary<Int32, Transform> replaceDict) { }

}

