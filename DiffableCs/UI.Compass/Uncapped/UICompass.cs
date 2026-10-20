namespace Uncapped;

public class UICompass : MonoBehaviour
{
	[SerializeField]
	private UICompassColorData _colorData; //Field offset: 0x20
	[SerializeField]
	private LayerMask _raycastLayerMask; //Field offset: 0x28
	[Header("Screen Edges")]
	[SerializeField]
	private UICompassScreenEdge _top; //Field offset: 0x30
	[SerializeField]
	private UICompassScreenEdge _bottom; //Field offset: 0x38
	[SerializeField]
	private UICompassScreenEdge _left; //Field offset: 0x40
	[SerializeField]
	private UICompassScreenEdge _right; //Field offset: 0x48
	[Header("Warning")]
	[SerializeField]
	private Image _warningIcon; //Field offset: 0x50
	[SerializeField]
	private float _warningDistanceFromScreenEdge; //Field offset: 0x58
	[SerializeField]
	private float _uiAvoidanceDistance; //Field offset: 0x5C
	[SerializeField]
	private Transform _warningArrowRotation; //Field offset: 0x60
	[SerializeField]
	[Tooltip("Time in seconds for a warning to play")]
	private float _warningDuration; //Field offset: 0x68
	private Camera _uiCamera; //Field offset: 0x70
	private Camera _sceneCamera; //Field offset: 0x78
	private CanvasScaler _rootGameCanvasScaler; //Field offset: 0x80
	private float _startTime; //Field offset: 0x88
	private Vector3 _lastAlertPosition; //Field offset: 0x8C
	private Nullable<Vector3> _nextAlertPosition; //Field offset: 0x98
	private UICompassScreenEdge[] _allEdges; //Field offset: 0xA8
	private Vector3 _raycastDirection; //Field offset: 0xB0
	private float _raycastDistance; //Field offset: 0xBC

	private float VisibleScreenHeight
	{
		private get { } //Length: 192
	}

	private float VisibleScreenWidth
	{
		private get { } //Length: 192
	}

	public UICompass() { }

	public void Create(Camera uiCamera, Camera sceneCamera, CanvasScaler rootGameCanvasScaler) { }

	private float get_VisibleScreenHeight() { }

	private float get_VisibleScreenWidth() { }

	private Vector2 GetAlertViewSpaceDirection() { }

	public void Hide() { }

	protected void OnDrawGizmosSelected() { }

	public void ShowPointAt(Vector3 worldPosition) { }

	protected void Update() { }

	private void UpdateScreenEdges(UICompassScreenEdge activeScreenEdge) { }

	private Vector2 UpdateWarningOnEdges(Vector2 normalizedViewSpaceDirection) { }

	private void UpdateWarnings() { }

}

