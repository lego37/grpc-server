namespace Uncapped.UI;

public class HotkeyBindingResultModel
{
	public static InputActionPanelMappingTable InputActionPanelMappingTable; //Field offset: 0x0
	public IntKey<InputActionPanelMapping> TargetInputAction; //Field offset: 0x10
	public List<IntKey`1<InputActionPanelMapping>> ConflictInputActions; //Field offset: 0x18
	public BindResultType BindResult; //Field offset: 0x20

	private static HotkeyBindingResultModel() { }

	public HotkeyBindingResultModel(IntKey<InputActionPanelMapping> targetInputAction, BindResultType bindResult) { }

}

