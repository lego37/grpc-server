namespace UnityEngine.Rendering;

public struct GlobalXRSettings
{
	public bool singlePass; //Field offset: 0x0
	public bool occlusionMesh; //Field offset: 0x1
	public bool cameraJitter; //Field offset: 0x2
	public bool allowMotionBlur; //Field offset: 0x3

	internal static GlobalXRSettings NewDefault() { }

}

