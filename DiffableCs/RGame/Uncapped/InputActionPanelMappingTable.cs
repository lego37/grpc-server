namespace Uncapped;

[CreateAssetMenu(fileName = "InputActionPanelMappingTable", menuName = "Scriptable Objects/Tables/InputAction PanelMapping Table", order = 1)]
public class InputActionPanelMappingTable : IntTable<InputActionPanelMapping, InputActionPanelMappingTable>
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_0
	{
		public InputAction inputAction; //Field offset: 0x10
		public int bindingIndex; //Field offset: 0x18

		public <>c__DisplayClass4_0() { }

		internal bool <GetIntKeyByInputActionAndBindingIndex>b__0(InputActionPanelMapping element) { }

	}


	public InputActionPanelMappingTable() { }

	public IntKey<InputActionPanelMapping> GetIntKeyByInputActionAndBindingIndex(InputAction inputAction, int bindingIndex) { }

	public bool HasUnboundHotkey() { }

	public IntKey<InputActionPanelMapping> PanelSlotToInputActionIntKey(InputActionPanelType panelType, int slotIndex) { }

	public List<IntKey`1<InputActionPanelMapping>> ResolveConflictInputActions(IntKey<InputActionPanelMapping> targetIntKey) { }

	public void UpdateCorrespondingInputBindings(InputActionPanelMapping inputActionElement) { }

}

