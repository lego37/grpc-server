namespace Uncapped;

public class AICharacter : IntegerElement<AICharacter, AICharacterTable>
{
	public AICharacterDefinition AICharacterDefinition; //Field offset: 0x18

	public AICharacter() { }

	public virtual string GetName() { }

	public AICharacter ToProto() { }

}

