namespace Uncapped;

public class KeyboardTranslationElement : IntegerElement<KeyboardTranslationElement, KeyboardTranslationTable>
{
	[SerializeField]
	private string _keyboardLayoutId; //Field offset: 0x18
	[SerializeField]
	private KeyboardTranslationDefinition _keyboardTranslationDefinition; //Field offset: 0x20

	public KeyboardTranslationDefinition Definition
	{
		 get { } //Length: 5
	}

	public string KeyboardLayoutId
	{
		 get { } //Length: 5
	}

	public KeyboardTranslationElement() { }

	public KeyboardTranslationDefinition get_Definition() { }

	public string get_KeyboardLayoutId() { }

	public virtual string GetName() { }

}

