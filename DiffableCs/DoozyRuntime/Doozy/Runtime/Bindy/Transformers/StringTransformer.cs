namespace Doozy.Runtime.Bindy.Transformers;

[CreateAssetMenu(fileName = "String", menuName = "Doozy/Bindy/Transformer/String", order = -950)]
public class StringTransformer : ValueTransformer
{
	[SerializeField]
	private string StringFormat; //Field offset: 0x20

	public virtual string description
	{
		 get { } //Length: 49
	}

	protected virtual Type[] fromTypes
	{
		 get { } //Length: 284
	}

	public string stringFormat
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	protected virtual Type[] toTypes
	{
		 get { } //Length: 284
	}

	public StringTransformer() { }

	public virtual string get_description() { }

	protected virtual Type[] get_fromTypes() { }

	public string get_stringFormat() { }

	protected virtual Type[] get_toTypes() { }

	public void set_stringFormat(string value) { }

	public virtual object Transform(object source, object target) { }

}

