namespace Uncapped;

[CreateAssetMenu(fileName = "KeyboardTranslationTable", menuName = "Scriptable Objects/Tables/Keyboard Translation Table", order = 1)]
public class KeyboardTranslationTable : IntTable<KeyboardTranslationElement, KeyboardTranslationTable>
{
	public LocalizedString DefaultNoKeyString; //Field offset: 0x28
	public LocalizedString TooltipNoKeyString; //Field offset: 0x30
	public LocalizedString HotKeyNotFound; //Field offset: 0x38

	public KeyboardTranslationTable() { }

}

