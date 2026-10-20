namespace Uncapped;

public class MaterialPropertyName : IntegerElement<MaterialPropertyName, MaterialPropertyNameTable>
{
	[SerializeField]
	private string _name; //Field offset: 0x18
	private Nullable<Int32> _propertyId; //Field offset: 0x20

	public int PropertyId
	{
		 get { } //Length: 207
	}

	public MaterialPropertyName() { }

	public int get_PropertyId() { }

	public virtual string GetName() { }

}

