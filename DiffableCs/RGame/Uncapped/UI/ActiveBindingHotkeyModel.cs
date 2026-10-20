namespace Uncapped.UI;

public class ActiveBindingHotkeyModel : IObservableModel
{
	public bool IsPromptActive; //Field offset: 0x10
	public IntKey<InputActionPanelMapping> BindPromptHotKeyIntKey; //Field offset: 0x14
	public Action PromptVisibilityChanged; //Field offset: 0x18

	public ActiveBindingHotkeyModel(IntKey<InputActionPanelMapping> hotkeyIntKey, bool isPromptActive) { }

	public override void Observe(IModelObserver observer) { }

	public override void Unobserve(IModelObserver observer) { }

}

