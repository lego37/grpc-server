namespace UnityEngine.Rendering.HighDefinition;

public struct ProbeCapturePositionSettings
{
	[Obsolete("Since 2019.3, use ProbeCapturePositionSettings.NewDefault() instead.")]
	public static readonly ProbeCapturePositionSettings default; //Field offset: 0x0
	public Vector3 proxyPosition; //Field offset: 0x0
	public Quaternion proxyRotation; //Field offset: 0xC
	public Vector3 referencePosition; //Field offset: 0x1C
	public Quaternion referenceRotation; //Field offset: 0x28
	public Matrix4x4 influenceToWorld; //Field offset: 0x38

	private static ProbeCapturePositionSettings() { }

	public ProbeCapturePositionSettings(Vector3 proxyPosition, Quaternion proxyRotation, Matrix4x4 influenceToWorld) { }

	public ProbeCapturePositionSettings(Vector3 proxyPosition, Quaternion proxyRotation, Vector3 referencePosition, Quaternion referenceRotation, Matrix4x4 influenceToWorld) { }

	public static ProbeCapturePositionSettings ComputeFrom(HDProbe probe, Transform reference) { }

	private static ProbeCapturePositionSettings ComputeFrom(HDProbe probe, Vector3 referencePosition, Quaternion referenceRotation) { }

	public static ProbeCapturePositionSettings ComputeFromMirroredReference(HDProbe probe, Vector3 referencePosition) { }

	public Hash128 ComputeHash() { }

	public static ProbeCapturePositionSettings NewDefault() { }

}

