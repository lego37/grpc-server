namespace UnityEngine;

[NativeHeader("Runtime/Graphics/LightingSettings.h")]
[PreventReadOnlyInstanceModification]
public sealed class LightingSettings : object
{

	[NativeName("EnableBakedLightmaps")]
	public bool bakedGI
	{
		 get { } //Length: 78
		 set { } //Length: 93
	}

	[NativeName("RealtimeEnvironmentLighting")]
	public bool realtimeEnvironmentLighting
	{
		 get { } //Length: 78
		 set { } //Length: 93
	}

	[NativeName("EnableRealtimeLightmaps")]
	public bool realtimeGI
	{
		 get { } //Length: 78
		 set { } //Length: 93
	}

	public LightingSettings() { }

	public bool get_bakedGI() { }

	public bool get_realtimeEnvironmentLighting() { }

	public bool get_realtimeGI() { }

	private static void Internal_Create(LightingSettings self) { }

	[RequiredByNativeCode]
	internal void LightingSettingsDontStripMe() { }

	public void set_bakedGI(bool value) { }

	public void set_realtimeEnvironmentLighting(bool value) { }

	public void set_realtimeGI(bool value) { }

}

