namespace UnityEngine.Rendering.HighDefinition;

[Flags]
[Obsolete]
internal enum ObsoleteCaptureSettingsOverrides
{
	ClearColorMode = 4,
	BackgroundColorHDR = 8,
	ClearDepth = 16,
	CullingMask = 32,
	UseOcclusionCulling = 64,
	VolumeLayerMask = 128,
	VolumeAnchorOverride = 256,
	Projection = 512,
	NearClip = 1024,
	FarClip = 2048,
	FieldOfview = 4096,
	OrphographicSize = 8192,
	RenderingPath = 16384,
	ShadowDistance = 262144,
}

