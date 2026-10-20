namespace Plugins.Animate_UI_Materials;

[AddComponentMenu("UI/Animate UI Material/GraphicPropertyOverrideRange")]
public class GraphicPropertyOverrideRange : GraphicPropertyOverride<Single>
{

	public GraphicPropertyOverrideRange() { }

	public virtual void ApplyModifiedProperty(Material material) { }

	public virtual bool GetDefaultValue(Material material, out float defaultValue) { }

}

