namespace UnityEngine.Rendering.HighDefinition;

[GenerateHLSL(PackingRules::Exact (0), True, False, False, 1, False, False, False, -1, ".\\Packages\\com.unity.render-pipelines.high-definition@14.0.11\\Runtime\\Lighting\\LightLoop\\LightLoop.cs", needAccessors = False, generateCBuffer = True)]
internal struct ShaderVariablesLightList
{
	[CompilerGenerated]
	[UnsafeValueType]
	internal struct <g_mInvProjectionArr>e__FixedBuffer
	{
		public float FixedElementField; //Field offset: 0x0

	}

	[CompilerGenerated]
	[UnsafeValueType]
	internal struct <g_mInvScrProjectionArr>e__FixedBuffer
	{
		public float FixedElementField; //Field offset: 0x0

	}

	[CompilerGenerated]
	[UnsafeValueType]
	internal struct <g_mProjectionArr>e__FixedBuffer
	{
		public float FixedElementField; //Field offset: 0x0

	}

	[CompilerGenerated]
	[UnsafeValueType]
	internal struct <g_mScrProjectionArr>e__FixedBuffer
	{
		public float FixedElementField; //Field offset: 0x0

	}

	[FixedBuffer(typeof(float, 32)]
	[HLSLArray(2, typeof(Matrix4x4))]
	public <g_mInvScrProjectionArr>e__FixedBuffer g_mInvScrProjectionArr; //Field offset: 0x0
	[FixedBuffer(typeof(float, 32)]
	[HLSLArray(2, typeof(Matrix4x4))]
	public <g_mScrProjectionArr>e__FixedBuffer g_mScrProjectionArr; //Field offset: 0x80
	[FixedBuffer(typeof(float, 32)]
	[HLSLArray(2, typeof(Matrix4x4))]
	public <g_mInvProjectionArr>e__FixedBuffer g_mInvProjectionArr; //Field offset: 0x100
	[FixedBuffer(typeof(float, 32)]
	[HLSLArray(2, typeof(Matrix4x4))]
	public <g_mProjectionArr>e__FixedBuffer g_mProjectionArr; //Field offset: 0x180
	public Vector4 g_screenSize; //Field offset: 0x200
	public Vector2Int g_viDimensions; //Field offset: 0x210
	public int g_iNrVisibLights; //Field offset: 0x218
	public uint g_isOrthographic; //Field offset: 0x21C
	public uint g_BaseFeatureFlags; //Field offset: 0x220
	public int g_iNumSamplesMSAA; //Field offset: 0x224
	public uint _EnvLightIndexShift; //Field offset: 0x228
	public uint _DecalIndexShift; //Field offset: 0x22C

}

