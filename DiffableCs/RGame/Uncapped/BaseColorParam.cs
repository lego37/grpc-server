namespace Uncapped;

public abstract class BaseColorParam : ShaderParam
{

	public abstract Color Color
	{
		 get { } //Length: 0
	}

	protected BaseColorParam() { }

	public abstract Color get_Color() { }

	public virtual void UpdateMaterial(Material material) { }

	public virtual void UpdatePropertyBlock(MaterialPropertyBlock propertyBlock) { }

	public virtual void UpdateVisualEffect(VisualEffect visualEffect) { }

}

