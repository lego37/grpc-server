namespace UnityEngine.Rendering.HighDefinition;

internal class SkyUpdateContext
{
	private SkySettings m_SkySettings; //Field offset: 0x10
	[CompilerGenerated]
	private SkyRenderer <skyRenderer>k__BackingField; //Field offset: 0x18
	public int cachedSkyRenderingContextId; //Field offset: 0x20
	private CloudSettings m_CloudSettings; //Field offset: 0x28
	[CompilerGenerated]
	private CloudRenderer <cloudRenderer>k__BackingField; //Field offset: 0x30
	public int skyParametersHash; //Field offset: 0x38
	public float currentUpdateTime; //Field offset: 0x3C
	private VolumetricClouds m_VolumetricClouds; //Field offset: 0x40
	[CompilerGenerated]
	private bool <settingsHadBigDifferenceWithPrev>k__BackingField; //Field offset: 0x48

	public private CloudRenderer cloudRenderer
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public CloudSettings cloudSettings
	{
		 get { } //Length: 5
		 set { } //Length: 1078
	}

	public private bool settingsHadBigDifferenceWithPrev
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private SkyRenderer skyRenderer
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public SkySettings skySettings
	{
		 get { } //Length: 5
		 set { } //Length: 1263
	}

	public VolumetricClouds volumetricClouds
	{
		 get { } //Length: 5
		 set { } //Length: 358
	}

	public SkyUpdateContext() { }

	public void Cleanup() { }

	[CompilerGenerated]
	public CloudRenderer get_cloudRenderer() { }

	public CloudSettings get_cloudSettings() { }

	[CompilerGenerated]
	public bool get_settingsHadBigDifferenceWithPrev() { }

	[CompilerGenerated]
	public SkyRenderer get_skyRenderer() { }

	public SkySettings get_skySettings() { }

	public VolumetricClouds get_volumetricClouds() { }

	public bool HasClouds() { }

	public bool HasVolumetricClouds() { }

	public bool IsValid() { }

	public void Reset() { }

	[CompilerGenerated]
	private void set_cloudRenderer(CloudRenderer value) { }

	public void set_cloudSettings(CloudSettings value) { }

	[CompilerGenerated]
	private void set_settingsHadBigDifferenceWithPrev(bool value) { }

	[CompilerGenerated]
	private void set_skyRenderer(SkyRenderer value) { }

	public void set_skySettings(SkySettings value) { }

	public void set_volumetricClouds(VolumetricClouds value) { }

}

