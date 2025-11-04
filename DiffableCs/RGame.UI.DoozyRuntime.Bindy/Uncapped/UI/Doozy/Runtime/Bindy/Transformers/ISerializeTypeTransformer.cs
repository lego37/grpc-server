namespace Uncapped.UI.Doozy.Runtime.Bindy.Transformers;

public interface ISerializeTypeTransformer
{

	public string BackingFieldName
	{
		 get { } //Length: 0
	}

	public SerializableType SerializableType
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public string get_BackingFieldName() { }

	public SerializableType get_SerializableType() { }

	public void set_SerializableType(SerializableType value) { }

}

