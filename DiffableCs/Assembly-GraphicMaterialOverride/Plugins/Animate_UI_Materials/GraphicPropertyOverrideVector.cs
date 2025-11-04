namespace Plugins.Animate_UI_Materials;

[AddComponentMenu("UI/Animate UI Material/GraphicPropertyOverrideVector")]
public class GraphicPropertyOverrideVector : GraphicPropertyOverride<Vector4>
{

	public GraphicPropertyOverrideVector() { }

	public virtual void ApplyModifiedProperty(Material material) { }

	public virtual bool GetDefaultValue(Material material, out Vector4 defaultValue) { }

}

