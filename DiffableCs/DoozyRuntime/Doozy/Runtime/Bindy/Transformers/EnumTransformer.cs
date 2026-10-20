namespace Doozy.Runtime.Bindy.Transformers;

[CreateAssetMenu(fileName = "Enum", menuName = "Doozy/Bindy/Transformer/Enum", order = -950)]
public class EnumTransformer : ValueTransformer
{
	[SerializeField]
	private bool UseEnumName; //Field offset: 0x20

	public virtual string description
	{
		 get { } //Length: 49
	}

	protected virtual Type[] fromTypes
	{
		 get { } //Length: 284
	}

	protected virtual Type[] toTypes
	{
		 get { } //Length: 284
	}

	public bool useEnumName
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public EnumTransformer() { }

	public virtual string get_description() { }

	protected virtual Type[] get_fromTypes() { }

	protected virtual Type[] get_toTypes() { }

	public bool get_useEnumName() { }

	public void set_useEnumName(bool value) { }

	public virtual object Transform(object source, object target) { }

}

