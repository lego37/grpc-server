namespace Plugins.Animate_UI_Materials;

[AddComponentMenu("UI/Animate UI Material/GraphicPropertyOverrideColor")]
public class GraphicPropertyOverrideColor : GraphicPropertyOverride<Color>
{

	public GraphicPropertyOverrideColor() { }

	public virtual void ApplyModifiedProperty(Material material) { }

	public virtual bool GetDefaultValue(Material material, out Color defaultValue) { }

}

