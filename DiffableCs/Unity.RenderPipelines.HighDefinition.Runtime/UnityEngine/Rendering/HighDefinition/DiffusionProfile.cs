namespace UnityEngine.Rendering.HighDefinition;

internal class DiffusionProfile : IEquatable<DiffusionProfile>
{
	internal enum TexturingMode
	{
		PreAndPostScatter = 0,
		PostScatter = 1,
	}

	internal enum TransmissionMode
	{
		Regular = 0,
		ThinObject = 1,
	}

	[ColorUsage(False, False)]
	public Color scatteringDistance; //Field offset: 0x10
	[Min(0)]
	public float scatteringDistanceMultiplier; //Field offset: 0x20
	[ColorUsage(False, True)]
	public Color transmissionTint; //Field offset: 0x24
	public TexturingMode texturingMode; //Field offset: 0x34
	public TransmissionMode transmissionMode; //Field offset: 0x38
	public Vector2 thicknessRemap; //Field offset: 0x3C
	public float worldScale; //Field offset: 0x44
	public float ior; //Field offset: 0x48
	[CompilerGenerated]
	private Vector3 <shapeParam>k__BackingField; //Field offset: 0x4C
	[CompilerGenerated]
	private float <filterRadius>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private float <maxScatteringDistance>k__BackingField; //Field offset: 0x5C
	public uint hash; //Field offset: 0x60

	public private float filterRadius
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float maxScatteringDistance
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private Vector3 shapeParam
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public DiffusionProfile(bool dontUseDefaultConstructor) { }

	private static float DisneyProfile(float r, float s) { }

	private static float DisneyProfileCdf(float r, float s) { }

	private static float DisneyProfileCdfDerivative1(float r, float s) { }

	private static float DisneyProfileCdfDerivative2(float r, float s) { }

	private static float DisneyProfileCdfInverse(float p, float s) { }

	private static float DisneyProfilePdf(float r, float s) { }

	public override bool Equals(DiffusionProfile other) { }

	[CompilerGenerated]
	public float get_filterRadius() { }

	[CompilerGenerated]
	public float get_maxScatteringDistance() { }

	[CompilerGenerated]
	public Vector3 get_shapeParam() { }

	public void ResetToDefault() { }

	private static float SampleBurleyDiffusionProfile(float u, float rcpS) { }

	[CompilerGenerated]
	private void set_filterRadius(float value) { }

	[CompilerGenerated]
	private void set_maxScatteringDistance(float value) { }

	[CompilerGenerated]
	private void set_shapeParam(Vector3 value) { }

	private void UpdateKernel() { }

	internal void Validate() { }

}

