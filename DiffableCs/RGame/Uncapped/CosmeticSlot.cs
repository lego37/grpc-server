namespace Uncapped;

public class CosmeticSlot : IntegerElement<CosmeticSlot, CosmeticSlotTable>
{
	private CosmeticSlotLabelFilter _labelFilter; //Field offset: 0x18
	public IntKey<CosmeticSlotLabel> Label; //Field offset: 0x20
	[SerializeReference]
	public ICosmeticSlotMetadata[] Metadata; //Field offset: 0x28
	public IntKey<CosmeticItem> DefaultItem; //Field offset: 0x30

	private string CosmeticSlotLabelsName
	{
		private get { } //Length: 250
	}

	[Tooltip("The name determined by the editor by inspecting the filter")]
	public string EditorDeterminedName
	{
		 get { } //Length: 20
	}

	public CosmeticSlotLabelFilter LabelFilter
	{
		 get { } //Length: 392
	}

	public CosmeticSlot() { }

	public bool FilterItem(CosmeticDefinition cosmeticDefinition) { }

	private string get_CosmeticSlotLabelsName() { }

	public string get_EditorDeterminedName() { }

	public CosmeticSlotLabelFilter get_LabelFilter() { }

	public virtual string GetName() { }

	private void InvalidateLabelFilter() { }

	private bool IsLabelInvalid() { }

}

