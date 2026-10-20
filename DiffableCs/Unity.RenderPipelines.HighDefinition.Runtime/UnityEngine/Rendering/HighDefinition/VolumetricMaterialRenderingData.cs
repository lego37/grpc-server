namespace UnityEngine.Rendering.HighDefinition;

[GenerateHLSL(PackingRules::Exact (0), True, False, False, 1, False, False, False, -1, ".\\Packages\\com.unity.render-pipelines.high-definition@14.0.11\\Runtime\\Lighting\\VolumetricLighting\\HDRenderPipeline.VolumetricLighting.cs", needAccessors = False)]
internal struct VolumetricMaterialRenderingData
{
	[CompilerGenerated]
	[UnsafeValueType]
	internal struct <obbVertexPositionWS>e__FixedBuffer
	{
		public float FixedElementField; //Field offset: 0x0

	}

	public Vector4 viewSpaceBounds; //Field offset: 0x0
	public uint startSliceIndex; //Field offset: 0x10
	public uint sliceCount; //Field offset: 0x14
	public uint padding0; //Field offset: 0x18
	public uint padding1; //Field offset: 0x1C
	[FixedBuffer(typeof(float, 32)]
	[HLSLArray(8, typeof(Vector4))]
	public <obbVertexPositionWS>e__FixedBuffer obbVertexPositionWS; //Field offset: 0x20

}

