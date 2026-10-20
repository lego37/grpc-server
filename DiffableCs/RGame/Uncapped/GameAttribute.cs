namespace Uncapped;

public class GameAttribute
{
	[FormerlySerializedAs("type")]
	[SerializeField]
	private AttributeType _type; //Field offset: 0x10
	[FormerlySerializedAs("value")]
	[SerializeField]
	private float _value; //Field offset: 0x14

	public AttributeType Type
	{
		 get { } //Length: 112
	}

	public float Value
	{
		 get { } //Length: 6
	}

	public GameAttribute() { }

	public static GameAttribute Create(AttributeType type, float value) { }

	public void FromProto(EntityAttribute proto) { }

	public AttributeType get_Type() { }

	public float get_Value() { }

	private IEnumerable GetValidEnumValues() { }

	public EntityAttribute ToProto(bool useStrictTimeConversion) { }

}

