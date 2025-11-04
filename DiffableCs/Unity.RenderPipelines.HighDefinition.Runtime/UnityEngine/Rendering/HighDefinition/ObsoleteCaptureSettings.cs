namespace UnityEngine.Rendering.HighDefinition;

[Obsolete]
internal class ObsoleteCaptureSettings
{
	public static ObsoleteCaptureSettings default; //Field offset: 0x0
	public ObsoleteCaptureSettingsOverrides overrides; //Field offset: 0x10
	public ClearColorMode clearColorMode; //Field offset: 0x14
	[ColorUsage(True, True)]
	public Color backgroundColorHDR; //Field offset: 0x18
	public bool clearDepth; //Field offset: 0x28
	public LayerMask cullingMask; //Field offset: 0x2C
	public bool useOcclusionCulling; //Field offset: 0x30
	public LayerMask volumeLayerMask; //Field offset: 0x34
	public Transform volumeAnchorOverride; //Field offset: 0x38
	public CameraProjection projection; //Field offset: 0x40
	public float nearClipPlane; //Field offset: 0x44
	public float farClipPlane; //Field offset: 0x48
	public float fieldOfView; //Field offset: 0x4C
	public float orthographicSize; //Field offset: 0x50
	public int renderingPath; //Field offset: 0x54
	public float shadowDistance; //Field offset: 0x58

	private static ObsoleteCaptureSettings() { }

	public ObsoleteCaptureSettings() { }

}

