namespace Plugins.Animate_UI_Materials;

public interface IMaterialPropertyModifier
{

	public bool enabled
	{
		 get { } //Length: 0
	}

	public string PropertyName
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public void ApplyModifiedProperty(Material material) { }

	public bool get_enabled() { }

	public string get_PropertyName() { }

	public void ResetPropertyToDefault() { }

	public void set_PropertyName(string value) { }

}

