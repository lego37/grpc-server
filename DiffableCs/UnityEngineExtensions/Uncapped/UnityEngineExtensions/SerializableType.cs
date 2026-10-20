namespace Uncapped.UnityEngineExtensions;

public class SerializableType
{
	[HideInInspector]
	[SerializeField]
	private string _typeName; //Field offset: 0x10
	[HideInInspector]
	[SerializeField]
	private String[] _genericTypeArgs; //Field offset: 0x18
	private Type _type; //Field offset: 0x20

	public Type Type
	{
		 get { } //Length: 197
		 set { } //Length: 414
	}

	public SerializableType() { }

	public Type get_Type() { }

	public Type ReadType(bool isValidation = false) { }

	public void set_Type(Type value) { }

	private void WriteType() { }

}

