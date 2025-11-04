namespace Uncapped;

[RequireComponent(typeof(Toggle))]
public class BindToggleToInputAction : AbstractBindButtonToInputAction
{
	[SerializeField]
	protected Toggle _toggleButton; //Field offset: 0x50
	protected bool _buttonActivated; //Field offset: 0x58
	private bool _hotKeyDelayActivationVisual; //Field offset: 0x59

	protected virtual Selectable Button
	{
		 get { } //Length: 5
	}

	public bool IsInteractable
	{
		 get { } //Length: 30
	}

	public BindToggleToInputAction() { }

	protected void CleanToggleButtonHotKeyState() { }

	protected virtual Selectable get_Button() { }

	public bool get_IsInteractable() { }

	protected virtual void PerformButtonDown(ButtonActivationInfo buttonActivationInfo) { }

	protected virtual void PerformButtonUp(ButtonActivationInfo buttonActivationInfo) { }

	protected virtual void RegisterButtonActionListener() { }

	public void SetActivated(ButtonActivationInfo buttonActivationInfo, bool activated) { }

	private void Toggle_ValueChanged(bool isOn) { }

	protected virtual void UnregisterButtonActionListener() { }

}

