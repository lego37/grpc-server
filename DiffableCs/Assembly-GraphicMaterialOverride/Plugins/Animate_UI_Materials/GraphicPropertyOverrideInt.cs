namespace Plugins.Animate_UI_Materials;

[AddComponentMenu("UI/Animate UI Material/GraphicPropertyOverrideInt")]
public class GraphicPropertyOverrideInt : GraphicPropertyOverride<Int32>
{

	public GraphicPropertyOverrideInt() { }

	public virtual void ApplyModifiedProperty(Material material) { }

	public virtual bool GetDefaultValue(Material material, out int defaultValue) { }

}

