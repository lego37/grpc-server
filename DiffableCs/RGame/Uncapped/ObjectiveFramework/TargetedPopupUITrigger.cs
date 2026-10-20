namespace Uncapped.ObjectiveFramework;

public abstract class TargetedPopupUITrigger
{
	public TargetedPopupUIProperties Properties; //Field offset: 0x10
	protected TargetedPopupUIDependencies _dependencies; //Field offset: 0x50
	protected List<TargetedPopupUIBase> _popupList; //Field offset: 0x58

	protected TargetedPopupUITrigger() { }

	private bool CheckShouldRelease(TargetedPopupUIBase popup) { }

	public override void Init(TargetedPopupUIDependencies deps) { }

	public override void Release() { }

	public abstract void TriggerPopup() { }

	public override void Update() { }

}

