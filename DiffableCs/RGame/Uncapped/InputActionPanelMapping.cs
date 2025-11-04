namespace Uncapped;

public class InputActionPanelMapping : IntegerElement<InputActionPanelMapping, InputActionPanelMappingTable>
{
	public InputActionPanelType PanelType; //Field offset: 0x18
	public Slot BuildPanelSlot; //Field offset: 0x1C
	public Slot UnitAbilityPanelSlot; //Field offset: 0x20
	public CommandCardPanelSlot CommandCardPanelSlot; //Field offset: 0x24
	[Tooltip("The input action that triggers this ability")]
	public IntKey<InputActionElement> PlayerInputAction; //Field offset: 0x28
	[Tooltip("The input binding which need to be modified for this entry")]
	public int BindingIndex; //Field offset: 0x2C
	[Tooltip("The corresponding input bindings that needs to be update together with this entry")]
	public InputActionBindingPair[] CorrespondingUpdateBindingPairs; //Field offset: 0x30
	public InputActionPanelType ConflictExceptPanelType; //Field offset: 0x38

	public string Name
	{
		 get { } //Length: 20
	}

	public InputActionPanelMapping() { }

	public string get_Name() { }

	public virtual string GetName() { }

	public bool MatchPanelTypeAndSlotIndex(InputActionPanelType panelType, int slotIndex) { }

}

