namespace Uncapped;

[RequireComponent(typeof(UISelectable))]
public class BindUISelectableToInputAction : AbstractBindButtonToInputAction
{
	protected UISelectable _button; //Field offset: 0x50
	public UnityEvent ClickEvent; //Field offset: 0x58

	protected virtual Selectable Button
	{
		 get { } //Length: 5
	}

	public BindUISelectableToInputAction() { }

	protected virtual void Awake() { }

	private void ClickButton() { }

	protected virtual Selectable get_Button() { }

	protected virtual void PerformButtonAction(ButtonActivationInfo buttonActivationInfo) { }

	protected virtual void RegisterButtonActionListener() { }

	protected virtual void UnregisterButtonActionListener() { }

}

