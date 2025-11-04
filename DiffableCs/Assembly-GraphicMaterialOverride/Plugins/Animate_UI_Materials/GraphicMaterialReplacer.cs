namespace Plugins.Animate_UI_Materials;

[AddComponentMenu("UI/Animate UI Material/GraphicMaterialReplacer")]
[ExecuteAlways]
public class GraphicMaterialReplacer : MonoBehaviour, IMaterialModifier
{
	[SerializeField]
	private Material material; //Field offset: 0x20

	public Material Material
	{
		 get { } //Length: 5
		 set { } //Length: 91
	}

	public GraphicMaterialReplacer() { }

	public Material get_Material() { }

	public override Material GetModifiedMaterial(Material baseMaterial) { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void set_Material(Material value) { }

	private void SetMaterialDirty() { }

}

