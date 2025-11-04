namespace Uncapped.ObjectiveFramework;

public class FocusFirePopupUITrigger : TargetedPopupUITrigger
{
	public IntKey<Ability> ReferenceAbility; //Field offset: 0x60

	public FocusFirePopupUITrigger() { }

	public virtual void Init(TargetedPopupUIDependencies deps) { }

	private void OnCastAtTarget(CastAtTargetSignal signal) { }

	public virtual void Release() { }

	public virtual void TriggerPopup() { }

}

