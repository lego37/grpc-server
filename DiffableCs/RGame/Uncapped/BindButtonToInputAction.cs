namespace Uncapped;

[RequireComponent(typeof(Button))]
public class BindButtonToInputAction : AbstractBindButtonToInputAction, IHighlightDataProvider
{
	protected Button _button; //Field offset: 0x50
	private bool _canShowHighlight; //Field offset: 0x58
	protected UIHighlightBehaviour _optionalHighlightBehaviour; //Field offset: 0x60

	protected virtual Selectable Button
	{
		 get { } //Length: 5
	}

	private override bool Uncapped.IHighlightDataProvider.Highlight
	{
		private get { } //Length: 20
	}

	public BindButtonToInputAction() { }

	protected virtual void Awake() { }

	private void ClickButton() { }

	protected virtual Selectable get_Button() { }

	protected void InitButtonVisual() { }

	protected virtual void PerformButtonDown(ButtonActivationInfo buttonActivationInfo) { }

	protected virtual void PerformButtonUp(ButtonActivationInfo buttonActivationInfo) { }

	protected override void RefreshButtonVisual() { }

	protected virtual void RegisterButtonActionListener() { }

	protected override bool ShouldHighlight() { }

	private override bool Uncapped.IHighlightDataProvider.get_Highlight() { }

	protected virtual void UnregisterButtonActionListener() { }

}

