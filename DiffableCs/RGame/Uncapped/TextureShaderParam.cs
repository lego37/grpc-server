namespace Uncapped;

public class TextureShaderParam : ShaderParam
{
	public Texture Texture; //Field offset: 0x20

	public TextureShaderParam() { }

	public virtual void UpdateMaterial(Material material) { }

	public virtual void UpdatePropertyBlock(MaterialPropertyBlock propertyBlock) { }

	public virtual void UpdateVisualEffect(VisualEffect visualEffect) { }

}

