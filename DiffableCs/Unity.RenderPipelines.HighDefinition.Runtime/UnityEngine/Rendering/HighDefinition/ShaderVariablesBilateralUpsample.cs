namespace UnityEngine.Rendering.HighDefinition;

[GenerateHLSL(PackingRules::Exact (0), True, False, False, 1, False, False, False, -1, ".\\Packages\\com.unity.render-pipelines.high-definition@14.0.11\\Runtime\\Lighting\\ScreenSpaceLighting\\BilateralUpsampleDef.cs", needAccessors = False, generateCBuffer = True)]
internal struct ShaderVariablesBilateralUpsample
{
	[CompilerGenerated]
	[UnsafeValueType]
	internal struct <_DistanceBasedWeights>e__FixedBuffer
	{
		public float FixedElementField; //Field offset: 0x0

	}

	[CompilerGenerated]
	[UnsafeValueType]
	internal struct <_TapOffsets>e__FixedBuffer
	{
		public float FixedElementField; //Field offset: 0x0

	}

	public Vector4 _HalfScreenSize; //Field offset: 0x0
	[FixedBuffer(typeof(float, 48)]
	[HLSLArray(12, typeof(Vector4))]
	public <_DistanceBasedWeights>e__FixedBuffer _DistanceBasedWeights; //Field offset: 0x10
	[FixedBuffer(typeof(float, 32)]
	[HLSLArray(8, typeof(Vector4))]
	public <_TapOffsets>e__FixedBuffer _TapOffsets; //Field offset: 0xD0

}

