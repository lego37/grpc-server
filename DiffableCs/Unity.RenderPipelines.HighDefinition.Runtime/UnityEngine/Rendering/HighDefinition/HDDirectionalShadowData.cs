namespace UnityEngine.Rendering.HighDefinition;

[GenerateHLSL(PackingRules::Exact (0), True, False, False, 1, False, False, False, -1, ".\\Packages\\com.unity.render-pipelines.high-definition@14.0.11\\Runtime\\Lighting\\Shadow\\HDShadowManager.cs", needAccessors = False)]
internal struct HDDirectionalShadowData
{
	[CompilerGenerated]
	[UnsafeValueType]
	internal struct <cascadeBorders>e__FixedBuffer
	{
		public float FixedElementField; //Field offset: 0x0

	}

	[CompilerGenerated]
	[UnsafeValueType]
	internal struct <sphereCascades>e__FixedBuffer
	{
		public float FixedElementField; //Field offset: 0x0

	}

	[FixedBuffer(typeof(float, 16)]
	[HLSLArray(4, typeof(Vector4))]
	public <sphereCascades>e__FixedBuffer sphereCascades; //Field offset: 0x0
	[SurfaceDataAttributes(null, False, False, FieldPrecision::Default (2), False, null, precision = FieldPrecision::Real (1))]
	public Vector4 cascadeDirection; //Field offset: 0x40
	[FixedBuffer(typeof(float, 4)]
	[HLSLArray(4, typeof(float)]
	[SurfaceDataAttributes(null, False, False, FieldPrecision::Default (2), False, null, precision = FieldPrecision::Real (1))]
	public <cascadeBorders>e__FixedBuffer cascadeBorders; //Field offset: 0x50

}

