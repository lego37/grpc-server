namespace Doozy.Runtime.Bindy.Transformers;

[CreateAssetMenu(fileName = "Boolean", menuName = "Doozy/Bindy/Transformer/Boolean", order = -950)]
public class BooleanTransformer : ValueTransformer
{
	[SerializeField]
	protected string TrueString; //Field offset: 0x20
	[SerializeField]
	protected string FalseString; //Field offset: 0x28

	public virtual string description
	{
		 get { } //Length: 49
	}

	public string falseString
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	protected virtual Type[] fromTypes
	{
		 get { } //Length: 284
	}

	protected virtual Type[] toTypes
	{
		 get { } //Length: 284
	}

	public string trueString
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	public BooleanTransformer() { }

	public virtual bool CanFormat(Type fromType, Type toType) { }

	public virtual string get_description() { }

	public string get_falseString() { }

	protected virtual Type[] get_fromTypes() { }

	protected virtual Type[] get_toTypes() { }

	public string get_trueString() { }

	public void set_falseString(string value) { }

	public void set_trueString(string value) { }

	public virtual object Transform(object source, object target) { }

}

