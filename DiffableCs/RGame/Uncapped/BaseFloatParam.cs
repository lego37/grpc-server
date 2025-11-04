namespace Uncapped;

public abstract class BaseFloatParam : ShaderParam
{

	public abstract float Float
	{
		 get { } //Length: 0
	}

	protected BaseFloatParam() { }

	public abstract float get_Float() { }

	public virtual void UpdateMaterial(Material material) { }

	public virtual void UpdatePropertyBlock(MaterialPropertyBlock propertyBlock) { }

	public virtual void UpdateVisualEffect(VisualEffect visualEffect) { }

}

