namespace UnityEngine.Rendering.HighDefinition;

[GenerateHLSL(PackingRules::Exact (0), True, False, False, 1, False, False, False, -1, ".\\Packages\\com.unity.render-pipelines.high-definition@14.0.11\\Runtime\\Lighting\\LightDefinition.cs", needAccessors = False, generateCBuffer = True)]
internal struct EnvLightReflectionDataRT
{
	[CompilerGenerated]
	[UnsafeValueType]
	internal struct <_CubeScaleOffsetRT>e__FixedBuffer
	{
		public float FixedElementField; //Field offset: 0x0

	}

	[CompilerGenerated]
	[UnsafeValueType]
	internal struct <_PlanarCaptureVPRT>e__FixedBuffer
	{
		public float FixedElementField; //Field offset: 0x0

	}

	[CompilerGenerated]
	[UnsafeValueType]
	internal struct <_PlanarScaleOffsetRT>e__FixedBuffer
	{
		public float FixedElementField; //Field offset: 0x0

	}

	public const int s_MaxPlanarReflections = 16; //Field offset: 0x0
	public const int s_MaxCubeReflections = 128; //Field offset: 0x0
	[FixedBuffer(typeof(float, 256)]
	[HLSLArray(16, typeof(Matrix4x4))]
	public <_PlanarCaptureVPRT>e__FixedBuffer _PlanarCaptureVPRT; //Field offset: 0x0
	[FixedBuffer(typeof(float, 64)]
	[HLSLArray(16, typeof(Vector4))]
	public <_PlanarScaleOffsetRT>e__FixedBuffer _PlanarScaleOffsetRT; //Field offset: 0x400
	[FixedBuffer(typeof(float, 512)]
	[HLSLArray(128, typeof(Vector4))]
	public <_CubeScaleOffsetRT>e__FixedBuffer _CubeScaleOffsetRT; //Field offset: 0x500

}

