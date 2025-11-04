namespace UnityEngine.Rendering.HighDefinition;

[Flags]
public enum ProbeSettingsFields
{
	none = 0,
	type = 1,
	mode = 2,
	lightingMultiplier = 4,
	lightingWeight = 8,
	lightingLightLayer = 16,
	lightingRangeCompression = 32,
	proxyUseInfluenceVolumeAsProxyVolume = 64,
	proxyCapturePositionProxySpace = 128,
	proxyCaptureRotationProxySpace = 256,
	proxyMirrorPositionProxySpace = 512,
	proxyMirrorRotationProxySpace = 1024,
	frustumFieldOfViewMode = 2048,
	frustumFixedValue = 4096,
	frustumAutomaticScale = 8192,
	frustumViewerScale = 16384,
	lightingFadeDistance = 32768,
	resolution = 65536,
	roughReflections = 131072,
	cubeResolution = 262144,
}

