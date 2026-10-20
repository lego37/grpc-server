namespace Uncapped;

public class UIDirectionalIndicator : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <ProcessUpdate>d__18 : IEnumerator<Single>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private float <>2__current; //Field offset: 0x14
		public UIDirectionalIndicator <>4__this; //Field offset: 0x18

		private override float System.Collections.Generic.IEnumerator<System.Single>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 6
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 177
		}

		[DebuggerHidden]
		public <ProcessUpdate>d__18(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override float System.Collections.Generic.IEnumerator<System.Single>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[SerializeField]
	private LayerMask _raycastLayerMask; //Field offset: 0x20
	[Header("Icon")]
	[SerializeField]
	private Image _icon; //Field offset: 0x28
	[SerializeField]
	private float _distanceFromScreenEdge; //Field offset: 0x30
	[SerializeField]
	private float _uiAvoidanceDistance; //Field offset: 0x34
	[SerializeField]
	private Transform _arrowRotation; //Field offset: 0x38
	private Camera _uiCamera; //Field offset: 0x40
	private Camera _sceneCamera; //Field offset: 0x48
	private CanvasScaler _rootGameCanvasScaler; //Field offset: 0x50
	private Vector3 _pointToPosition; //Field offset: 0x58
	private Vector3 _raycastDirection; //Field offset: 0x64
	private float _raycastDistance; //Field offset: 0x70
	private CoroutineHandle _updateHandle; //Field offset: 0x74

	private float VisibleScreenHeight
	{
		private get { } //Length: 192
	}

	private float VisibleScreenWidth
	{
		private get { } //Length: 192
	}

	public UIDirectionalIndicator() { }

	private float get_VisibleScreenHeight() { }

	private float get_VisibleScreenWidth() { }

	private Vector2 GetAlertViewSpaceDirection() { }

	public void Hide() { }

	private void HideInternal() { }

	public void Init(Camera uiCamera, Camera sceneCamera, CanvasScaler rootGameCanvasScaler) { }

	protected void OnDrawGizmosSelected() { }

	[IteratorStateMachine(typeof(<ProcessUpdate>d__18))]
	protected IEnumerator<Single> ProcessUpdate() { }

	public void Show() { }

	private void ShowInternal() { }

	public void ShowPointAt(Vector3 worldPosition) { }

	private void UpdateIndicator() { }

	private Vector2 UpdateWarningOnEdges(Vector2 normalizedViewSpaceDirection) { }

}

