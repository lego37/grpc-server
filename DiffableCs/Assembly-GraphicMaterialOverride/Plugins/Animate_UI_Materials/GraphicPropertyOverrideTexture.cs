namespace Plugins.Animate_UI_Materials;

[AddComponentMenu("UI/Animate UI Material/GraphicPropertyOverrideTexture")]
public class GraphicPropertyOverrideTexture : GraphicPropertyOverride<Texture>
{

	public GraphicPropertyOverrideTexture() { }

	public virtual void ApplyModifiedProperty(Material material) { }

	public virtual bool GetDefaultValue(Material material, out Texture defaultValue) { }

}

