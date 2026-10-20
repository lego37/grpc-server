namespace UnityEngine.Rendering.HighDefinition;

[AddComponentMenu(null)]
[ExecuteAlways]
public class StaticLightingSky : MonoBehaviour
{
	[SerializeField]
	private VolumeProfile m_Profile; //Field offset: 0x20
	private bool m_NeedUpdateStaticLightingSky; //Field offset: 0x28
	[FormerlySerializedAs("m_BakingSkyUniqueID")]
	[SerializeField]
	private int m_StaticLightingSkyUniqueID; //Field offset: 0x2C
	private int m_LastComputedHash; //Field offset: 0x30
	[SerializeField]
	private int m_StaticLightingCloudsUniqueID; //Field offset: 0x34
	private int m_LastComputedCloudHash; //Field offset: 0x38
	private SkySettings m_SkySettings; //Field offset: 0x40
	private SkySettings m_SkySettingsFromProfile; //Field offset: 0x48
	private CloudSettings m_CloudSettings; //Field offset: 0x50
	private CloudSettings m_CloudSettingsFromProfile; //Field offset: 0x58
	[SerializeField]
	private bool m_StaticLightingVolumetricClouds; //Field offset: 0x60
	private int m_LastComputedVolumetricCloudHash; //Field offset: 0x64
	private VolumetricClouds m_VolumetricClouds; //Field offset: 0x68
	private VolumetricClouds m_VolumetricCloudSettingsFromProfile; //Field offset: 0x70
	private List<SkySettings> m_VolumeSkyList; //Field offset: 0x78
	private List<CloudSettings> m_VolumeCloudsList; //Field offset: 0x80

	internal CloudSettings cloudSettings
	{
		internal get { } //Length: 331
	}

	public VolumeProfile profile
	{
		 get { } //Length: 5
		 set { } //Length: 747
	}

	internal SkySettings skySettings
	{
		internal get { } //Length: 331
	}

	public int staticLightingCloudsUniqueID
	{
		 get { } //Length: 4
		 set { } //Length: 10
	}

	public int staticLightingSkyUniqueID
	{
		 get { } //Length: 4
		 set { } //Length: 10
	}

	internal VolumetricClouds volumetricClouds
	{
		internal get { } //Length: 14
	}

	public StaticLightingSky() { }

	[CompilerGenerated]
	private bool <OnValidate>b__38_0(VolumeComponent x) { }

	[CompilerGenerated]
	private bool <OnValidate>b__38_1(VolumeComponent x) { }

	internal CloudSettings get_cloudSettings() { }

	public VolumeProfile get_profile() { }

	internal SkySettings get_skySettings() { }

	public int get_staticLightingCloudsUniqueID() { }

	public int get_staticLightingSkyUniqueID() { }

	internal VolumetricClouds get_volumetricClouds() { }

	private void GetCloudFromIDAndVolume(int cloudUniqueID, VolumeProfile profile, out CloudSettings cloudSetting, out Type cloudType) { }

	private void GetSkyFromIDAndVolume(int skyUniqueID, VolumeProfile profile, out SkySettings skySetting, out Type skyType) { }

	private void GetVolumetricCloudVolume(VolumeProfile profile, out VolumetricClouds volumetricClouds) { }

	private int InitComponentFromProfile(T component, T componentFromProfile, Type type) { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void OnValidate() { }

	private void ResetCloud() { }

	private void ResetSky() { }

	private void ResetVolumetricCloud() { }

	public void set_profile(VolumeProfile value) { }

	public void set_staticLightingCloudsUniqueID(int value) { }

	public void set_staticLightingSkyUniqueID(int value) { }

	private void Update() { }

	private void UpdateCurrentStaticLightingClouds() { }

	private void UpdateCurrentStaticLightingSky() { }

	private void UpdateCurrentStaticLightingVolumetricClouds() { }

	private bool VerifyProfileComponentsInitialized() { }

}

