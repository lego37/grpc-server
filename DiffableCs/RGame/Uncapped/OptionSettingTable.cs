namespace Uncapped;

[CreateAssetMenu(fileName = "OptionSettingTable", menuName = "Scriptable Objects/Tables/Option Setting Table", order = 1)]
public class OptionSettingTable : IntTable<OptionSettingElement, OptionSettingTable>
{
	public ShowUIObject ResetSettingPrompt; //Field offset: 0x28

	public OptionSettingTable() { }

}

