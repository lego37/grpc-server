namespace UnityEngine.Rendering.HighDefinition;

public struct CameraPositionSettings
{
	internal enum Mode
	{
		ComputeWorldToCameraMatrix = 0,
		UseWorldToCameraMatrixField = 1,
	}

	[Obsolete("Since 2019.3, use CameraPositionSettings.NewDefault() instead.")]
	public static readonly CameraPositionSettings default; //Field offset: 0x0
	public Mode mode; //Field offset: 0x0
	public Vector3 position; //Field offset: 0x4
	public Quaternion rotation; //Field offset: 0x10
	public Matrix4x4 worldToCameraMatrix; //Field offset: 0x20

	private static CameraPositionSettings() { }

	public Matrix4x4 ComputeWorldToCameraMatrix() { }

	public Matrix4x4 GetUsedWorldToCameraMatrix() { }

	public static CameraPositionSettings NewDefault() { }

}

