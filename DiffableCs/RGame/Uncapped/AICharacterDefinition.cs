namespace Uncapped;

[CreateAssetMenu(fileName = "AICharacterDefinition", menuName = "Scriptable Objects/AI Character Definition", order = 1)]
public class AICharacterDefinition : ScriptableObject
{
	public LocalizedString CharacterName; //Field offset: 0x18
	public Deck Deck; //Field offset: 0x20
	public Cosmetics Cosmetics; //Field offset: 0x28

	public AICharacterDefinition() { }

	public AICharacterDefinition ToProto() { }

}

