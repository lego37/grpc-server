namespace Plugins.Animate_UI_Materials;

[AddComponentMenu("UI/Animate UI Material/GraphicPropertyOverrideFloat")]
public class GraphicPropertyOverrideFloat : GraphicPropertyOverride<Single>
{

	public GraphicPropertyOverrideFloat() { }

	public virtual void ApplyModifiedProperty(Material material) { }

	public virtual bool GetDefaultValue(Material material, out float defaultValue) { }

}

