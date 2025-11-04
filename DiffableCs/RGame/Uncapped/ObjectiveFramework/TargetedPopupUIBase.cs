namespace Uncapped.ObjectiveFramework;

public abstract class TargetedPopupUIBase
{
	protected TargetedPopupUIProperties _properties; //Field offset: 0x10
	protected TargetedPopupUIDependencies _dependencies; //Field offset: 0x50
	protected uint _targetEntityId; //Field offset: 0x58
	protected Transform _targetTransform; //Field offset: 0x60
	protected UIMenuTutorialText _popupText; //Field offset: 0x68
	protected Camera _worldCamera; //Field offset: 0x70
	protected RectTransform _rectTransform; //Field offset: 0x78
	protected AsyncOperationHandle<GameObject> _instance; //Field offset: 0x80

	protected TargetedPopupUIBase() { }

	[CompilerGenerated]
	private void <CreatePopup>b__10_0(AsyncOperationHandle<GameObject> obj) { }

	protected void CreatePopup() { }

	protected void InitializeText(AsyncOperationHandle<GameObject> obj) { }

	public abstract bool KeepAlive() { }

	public abstract void Release() { }

	protected void ReleaseText() { }

	protected void UpdateFollow() { }

}

