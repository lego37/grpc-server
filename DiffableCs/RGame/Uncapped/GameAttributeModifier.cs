namespace Uncapped;

public class GameAttributeModifier
{
	[FormerlySerializedAs("modifier")]
	[SerializeField]
	private AttributeModifierType _modifier; //Field offset: 0x10
	[FormerlySerializedAs("attribute")]
	[SerializeField]
	private GameAttribute _attribute; //Field offset: 0x18

	public GameAttribute Attribute
	{
		 get { } //Length: 5
	}

	public AttributeModifierType Modifier
	{
		 get { } //Length: 112
	}

	public GameAttributeModifier() { }

	public static GameAttributeModifier Create(AttributeModifierType modifierType, GameAttribute attribute) { }

	public GameAttribute get_Attribute() { }

	public AttributeModifierType get_Modifier() { }

}

