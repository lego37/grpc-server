namespace Plugins.Animate_UI_Materials;

public abstract class GraphicPropertyOverride : GraphicPropertyOverride
{
	[SerializeField]
	protected T propertyValue; //Field offset: 0x0
	private T _previousValue; //Field offset: 0x0
	private bool _previousValueIsInit; //Field offset: 0x0

	public T PropertyValue
	{
		 get { } //Length: 11
		 set { } //Length: 25
	}

	protected GraphicPropertyOverride`1() { }

	public T get_PropertyValue() { }

	public abstract bool GetDefaultValue(Material material, out T defaultValue) { }

	private void LateUpdate() { }

	public void OnDidApplyAnimationProperties() { }

	public virtual void ResetPropertyToDefault() { }

	public void set_PropertyValue(T value) { }

}

