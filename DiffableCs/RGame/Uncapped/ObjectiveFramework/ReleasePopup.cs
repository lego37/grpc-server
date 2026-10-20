namespace Uncapped.ObjectiveFramework;

public class ReleasePopup : IScheduleTask
{
	private AsyncOperationHandle<GameObject> _instance; //Field offset: 0x10
	private CoroutineHandle _updatePosition; //Field offset: 0x30
	private Camera _worldCamera; //Field offset: 0x38
	private Camera _uiCamera; //Field offset: 0x40
	private Transform _follow; //Field offset: 0x48
	private RectTransform _rectTransform; //Field offset: 0x50
	private TargetPopupUIDefinition _definition; //Field offset: 0x58
	private UIMenuTutorialText _popupText; //Field offset: 0x60

	public ReleasePopup() { }

	[CompilerGenerated]
	private void <Follow>b__10_0(AsyncOperationHandle<GameObject> obj) { }

	public void Follow(Camera uiCamera, Camera worldCamera, TargetPopupUIDefinition popup, Transform target, Canvas rootCanvas) { }

	private void InitializeText(AsyncOperationHandle<GameObject> obj) { }

	private void ReleaseText() { }

	private override void Uncapped.IScheduleTask.DoTask() { }

	private override void Uncapped.IScheduleTask.Reset() { }

	private void UpdateFollow() { }

}

