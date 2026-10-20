namespace UnityEngine.Rendering.HighDefinition;

internal class SkyRenderingContext
{
	private SphericalHarmonicsL2 m_AmbientProbe; //Field offset: 0x10
	[CompilerGenerated]
	private ComputeBuffer <ambientProbeResult>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private ComputeBuffer <diffuseAmbientProbeBuffer>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private ComputeBuffer <volumetricAmbientProbeBuffer>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private ComputeBuffer <cloudAmbientProbeBuffer>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private RTHandle <skyboxCubemapRT>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private CubemapArray <skyboxBSDFCubemapArray>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private bool <supportsConvolution>k__BackingField; //Field offset: 0xB0
	internal bool ambientProbeIsReady; //Field offset: 0xB1

	public SphericalHarmonicsL2 ambientProbe
	{
		 get { } //Length: 67
	}

	public private ComputeBuffer ambientProbeResult
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private ComputeBuffer cloudAmbientProbeBuffer
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private ComputeBuffer diffuseAmbientProbeBuffer
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private CubemapArray skyboxBSDFCubemapArray
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private RTHandle skyboxCubemapRT
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private bool supportsConvolution
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public private ComputeBuffer volumetricAmbientProbeBuffer
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public SkyRenderingContext(int resolution, int bsdfCount, bool supportsConvolution, SphericalHarmonicsL2 ambientProbe, string name) { }

	public void Cleanup() { }

	public void ClearAmbientProbe() { }

	public SphericalHarmonicsL2 get_ambientProbe() { }

	[CompilerGenerated]
	public ComputeBuffer get_ambientProbeResult() { }

	[CompilerGenerated]
	public ComputeBuffer get_cloudAmbientProbeBuffer() { }

	[CompilerGenerated]
	public ComputeBuffer get_diffuseAmbientProbeBuffer() { }

	[CompilerGenerated]
	public CubemapArray get_skyboxBSDFCubemapArray() { }

	[CompilerGenerated]
	public RTHandle get_skyboxCubemapRT() { }

	[CompilerGenerated]
	public bool get_supportsConvolution() { }

	[CompilerGenerated]
	public ComputeBuffer get_volumetricAmbientProbeBuffer() { }

	public void OnComputeAmbientProbeDone(AsyncGPUReadbackRequest request) { }

	public void Reset() { }

	[CompilerGenerated]
	private void set_ambientProbeResult(ComputeBuffer value) { }

	[CompilerGenerated]
	private void set_cloudAmbientProbeBuffer(ComputeBuffer value) { }

	[CompilerGenerated]
	private void set_diffuseAmbientProbeBuffer(ComputeBuffer value) { }

	[CompilerGenerated]
	private void set_skyboxBSDFCubemapArray(CubemapArray value) { }

	[CompilerGenerated]
	private void set_skyboxCubemapRT(RTHandle value) { }

	[CompilerGenerated]
	private void set_supportsConvolution(bool value) { }

	[CompilerGenerated]
	private void set_volumetricAmbientProbeBuffer(ComputeBuffer value) { }

	public void UpdateAmbientProbe(in SphericalHarmonicsL2 probe) { }

}

