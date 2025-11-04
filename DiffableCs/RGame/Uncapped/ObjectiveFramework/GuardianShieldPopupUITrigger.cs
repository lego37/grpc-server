namespace Uncapped.ObjectiveFramework;

public class GuardianShieldPopupUITrigger : TargetedPopupUITrigger
{
	private uint _hqId; //Field offset: 0x60
	private bool _unitInDeck; //Field offset: 0x64

	public GuardianShieldPopupUITrigger() { }

	private void CreatePopup(uint entityId) { }

	private bool FindPopup(uint entityId) { }

	public virtual void Init(TargetedPopupUIDependencies deps) { }

	public virtual void TriggerPopup() { }

}

