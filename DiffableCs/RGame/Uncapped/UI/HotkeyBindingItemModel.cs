namespace Uncapped.UI;

public class HotkeyBindingItemModel : IObservableModel
{
	public IntKey<InputActionPanelMapping> InputActionIntKey; //Field offset: 0x10
	public Action BindingChanged; //Field offset: 0x18

	public HotkeyBindingItemModel(IntKey<InputActionPanelMapping> inputActionIntKey) { }

	public override void Observe(IModelObserver observer) { }

	public override void Unobserve(IModelObserver observer) { }

}

