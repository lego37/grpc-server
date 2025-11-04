namespace UnityEngine.Rendering.HighDefinition;

[GenerateHLSL(PackingRules::Exact (0), True, False, False, 1, False, False, False, -1, ".\\Packages\\com.unity.render-pipelines.high-definition@14.0.11\\Runtime\\ShaderLibrary\\ShaderVariablesXR.cs", needAccessors = False, generateCBuffer = True, constantRegister = 1)]
internal struct ShaderVariablesXR
{
	[CompilerGenerated]
	[UnsafeValueType]
	internal struct <_XRInvProjMatrix>e__FixedBuffer
	{
		public float FixedElementField; //Field offset: 0x0

	}

	[CompilerGenerated]
	[UnsafeValueType]
	internal struct <_XRInvViewMatrix>e__FixedBuffer
	{
		public float FixedElementField; //Field offset: 0x0

	}

	[CompilerGenerated]
	[UnsafeValueType]
	internal struct <_XRInvViewProjMatrix>e__FixedBuffer
	{
		public float FixedElementField; //Field offset: 0x0

	}

	[CompilerGenerated]
	[UnsafeValueType]
	internal struct <_XRNonJitteredViewProjMatrix>e__FixedBuffer
	{
		public float FixedElementField; //Field offset: 0x0

	}

	[CompilerGenerated]
	[UnsafeValueType]
	internal struct <_XRPixelCoordToViewDirWS>e__FixedBuffer
	{
		public float FixedElementField; //Field offset: 0x0

	}

	[CompilerGenerated]
	[UnsafeValueType]
	internal struct <_XRPrevInvViewProjMatrix>e__FixedBuffer
	{
		public float FixedElementField; //Field offset: 0x0

	}

	[CompilerGenerated]
	[UnsafeValueType]
	internal struct <_XRPrevViewProjMatrix>e__FixedBuffer
	{
		public float FixedElementField; //Field offset: 0x0

	}

	[CompilerGenerated]
	[UnsafeValueType]
	internal struct <_XRPrevViewProjMatrixNoCameraTrans>e__FixedBuffer
	{
		public float FixedElementField; //Field offset: 0x0

	}

	[CompilerGenerated]
	[UnsafeValueType]
	internal struct <_XRPrevWorldSpaceCameraPos>e__FixedBuffer
	{
		public float FixedElementField; //Field offset: 0x0

	}

	[CompilerGenerated]
	[UnsafeValueType]
	internal struct <_XRProjMatrix>e__FixedBuffer
	{
		public float FixedElementField; //Field offset: 0x0

	}

	[CompilerGenerated]
	[UnsafeValueType]
	internal struct <_XRViewMatrix>e__FixedBuffer
	{
		public float FixedElementField; //Field offset: 0x0

	}

	[CompilerGenerated]
	[UnsafeValueType]
	internal struct <_XRViewProjMatrix>e__FixedBuffer
	{
		public float FixedElementField; //Field offset: 0x0

	}

	[CompilerGenerated]
	[UnsafeValueType]
	internal struct <_XRViewProjMatrixNoCameraTrans>e__FixedBuffer
	{
		public float FixedElementField; //Field offset: 0x0

	}

	[CompilerGenerated]
	[UnsafeValueType]
	internal struct <_XRWorldSpaceCameraPos>e__FixedBuffer
	{
		public float FixedElementField; //Field offset: 0x0

	}

	[CompilerGenerated]
	[UnsafeValueType]
	internal struct <_XRWorldSpaceCameraPosViewOffset>e__FixedBuffer
	{
		public float FixedElementField; //Field offset: 0x0

	}

	[FixedBuffer(typeof(float, 32)]
	[HLSLArray(2, typeof(Matrix4x4))]
	public <_XRViewMatrix>e__FixedBuffer _XRViewMatrix; //Field offset: 0x0
	[FixedBuffer(typeof(float, 32)]
	[HLSLArray(2, typeof(Matrix4x4))]
	public <_XRInvViewMatrix>e__FixedBuffer _XRInvViewMatrix; //Field offset: 0x80
	[FixedBuffer(typeof(float, 32)]
	[HLSLArray(2, typeof(Matrix4x4))]
	public <_XRProjMatrix>e__FixedBuffer _XRProjMatrix; //Field offset: 0x100
	[FixedBuffer(typeof(float, 32)]
	[HLSLArray(2, typeof(Matrix4x4))]
	public <_XRInvProjMatrix>e__FixedBuffer _XRInvProjMatrix; //Field offset: 0x180
	[FixedBuffer(typeof(float, 32)]
	[HLSLArray(2, typeof(Matrix4x4))]
	public <_XRViewProjMatrix>e__FixedBuffer _XRViewProjMatrix; //Field offset: 0x200
	[FixedBuffer(typeof(float, 32)]
	[HLSLArray(2, typeof(Matrix4x4))]
	public <_XRInvViewProjMatrix>e__FixedBuffer _XRInvViewProjMatrix; //Field offset: 0x280
	[FixedBuffer(typeof(float, 32)]
	[HLSLArray(2, typeof(Matrix4x4))]
	public <_XRNonJitteredViewProjMatrix>e__FixedBuffer _XRNonJitteredViewProjMatrix; //Field offset: 0x300
	[FixedBuffer(typeof(float, 32)]
	[HLSLArray(2, typeof(Matrix4x4))]
	public <_XRPrevViewProjMatrix>e__FixedBuffer _XRPrevViewProjMatrix; //Field offset: 0x380
	[FixedBuffer(typeof(float, 32)]
	[HLSLArray(2, typeof(Matrix4x4))]
	public <_XRPrevInvViewProjMatrix>e__FixedBuffer _XRPrevInvViewProjMatrix; //Field offset: 0x400
	[FixedBuffer(typeof(float, 32)]
	[HLSLArray(2, typeof(Matrix4x4))]
	public <_XRPrevViewProjMatrixNoCameraTrans>e__FixedBuffer _XRPrevViewProjMatrixNoCameraTrans; //Field offset: 0x480
	[FixedBuffer(typeof(float, 32)]
	[HLSLArray(2, typeof(Matrix4x4))]
	public <_XRViewProjMatrixNoCameraTrans>e__FixedBuffer _XRViewProjMatrixNoCameraTrans; //Field offset: 0x500
	[FixedBuffer(typeof(float, 32)]
	[HLSLArray(2, typeof(Matrix4x4))]
	public <_XRPixelCoordToViewDirWS>e__FixedBuffer _XRPixelCoordToViewDirWS; //Field offset: 0x580
	[FixedBuffer(typeof(float, 8)]
	[HLSLArray(2, typeof(Vector4))]
	public <_XRWorldSpaceCameraPos>e__FixedBuffer _XRWorldSpaceCameraPos; //Field offset: 0x600
	[FixedBuffer(typeof(float, 8)]
	[HLSLArray(2, typeof(Vector4))]
	public <_XRWorldSpaceCameraPosViewOffset>e__FixedBuffer _XRWorldSpaceCameraPosViewOffset; //Field offset: 0x620
	[FixedBuffer(typeof(float, 8)]
	[HLSLArray(2, typeof(Vector4))]
	public <_XRPrevWorldSpaceCameraPos>e__FixedBuffer _XRPrevWorldSpaceCameraPos; //Field offset: 0x640

}

