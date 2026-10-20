namespace Uncapped;

public class OptionSettingElement : IntegerElement<OptionSettingElement, OptionSettingTable>
{
	public string Name; //Field offset: 0x18
	[SerializeReference]
	public OptionSettingModel OptionSettingItemModel; //Field offset: 0x20
	[SerializeReference]
	public IOptionSettingMeta MetaData; //Field offset: 0x28

	public OptionSettingElement() { }

	public virtual string GetName() { }

}

