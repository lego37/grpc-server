namespace Uncapped;

[CreateAssetMenu(fileName = "KeyboardTranslationDefinition", menuName = "Scriptable Objects/KeyboardTranslationDefinition", order = 1)]
public class KeyboardTranslationDefinition : ScriptableObject
{
	[SerializeField]
	private KeyDisplayNamePair[] _keyDisplayNamePairs; //Field offset: 0x18

	public KeyDisplayNamePair[] KeyDisplayNamePairs
	{
		 get { } //Length: 5
	}

	public KeyboardTranslationDefinition() { }

	public KeyDisplayNamePair[] get_KeyDisplayNamePairs() { }

}

