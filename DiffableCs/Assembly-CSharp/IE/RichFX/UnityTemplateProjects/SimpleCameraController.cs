namespace IE.RichFX.UnityTemplateProjects;

public class SimpleCameraController : MonoBehaviour
{
	private class CameraState
	{
		public float yaw; //Field offset: 0x10
		public float pitch; //Field offset: 0x14
		public float roll; //Field offset: 0x18
		public float x; //Field offset: 0x1C
		public float y; //Field offset: 0x20
		public float z; //Field offset: 0x24

		public CameraState() { }

		public void LerpTowards(CameraState target, float positionLerpPct, float rotationLerpPct) { }

		public void SetFromTransform(Transform t) { }

		public void Translate(Vector3 translation) { }

		public void UpdateTransform(Transform t) { }

	}

	private CameraState m_TargetCameraState; //Field offset: 0x20
	private CameraState m_InterpolatingCameraState; //Field offset: 0x28
	[Header("Movement Settings")]
	[Tooltip("Exponential boost factor on translation, controllable by mouse wheel.")]
	public float boost; //Field offset: 0x30
	[Range(0.001, 1)]
	[Tooltip("Time it takes to interpolate camera position 99% of the way to the target.")]
	public float positionLerpTime; //Field offset: 0x34
	[Header("Rotation Settings")]
	[Tooltip("X = Change in mouse position.\nY = Multiplicative factor for camera rotation.")]
	public AnimationCurve mouseSensitivityCurve; //Field offset: 0x38
	[Range(0.001, 1)]
	[Tooltip("Time it takes to interpolate camera rotation 99% of the way to the target.")]
	public float rotationLerpTime; //Field offset: 0x40
	[Tooltip("Whether or not to invert our Y axis for mouse input to rotation.")]
	public bool invertY; //Field offset: 0x44

	public SimpleCameraController() { }

	private Vector3 GetInputTranslationDirection() { }

	private void OnEnable() { }

	private void Update() { }

}

