namespace Plugins.Animate_UI_Materials;

[ExecuteAlways]
public abstract class GraphicPropertyOverride : MonoBehaviour, IMaterialPropertyModifier
{
	[SerializeField]
	protected string propertyName; //Field offset: 0x20
	protected int PropertyId; //Field offset: 0x28

	protected Graphic ParentGraphic
	{
		 get { } //Length: 556
	}

	protected GraphicMaterialOverride ParentOverride
	{
		 get { } //Length: 556
	}

	public override string PropertyName
	{
		 get { } //Length: 5
		 set { } //Length: 94
	}

	protected GraphicPropertyOverride() { }

	public abstract void ApplyModifiedProperty(Material material) { }

	protected Graphic get_ParentGraphic() { }

	protected GraphicMaterialOverride get_ParentOverride() { }

	public override string get_PropertyName() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private override bool Plugins.Animate_UI_Materials.IMaterialPropertyModifier.get_enabled() { }

	public abstract void ResetPropertyToDefault() { }

	public override void set_PropertyName(string value) { }

	public void SetMaterialDirty(bool renewId = false) { }

}

