namespace Uncapped;

public abstract class ShaderParam
{
	public string PropertyName; //Field offset: 0x10
	private Nullable<Int32> _propertyId; //Field offset: 0x18

	public int PropertyId
	{
		 get { } //Length: 207
	}

	protected ShaderParam() { }

	public int get_PropertyId() { }

	public abstract void UpdateMaterial(Material material) { }

	public abstract void UpdatePropertyBlock(MaterialPropertyBlock propertyBlock) { }

	public override void UpdateVisualEffect(VisualEffect visualEffect) { }

}

