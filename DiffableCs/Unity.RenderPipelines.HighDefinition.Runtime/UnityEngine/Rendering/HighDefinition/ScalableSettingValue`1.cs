namespace UnityEngine.Rendering.HighDefinition;

public class ScalableSettingValue
{
	[SerializeField]
	private T m_Override; //Field offset: 0x0
	[SerializeField]
	private bool m_UseOverride; //Field offset: 0x0
	[SerializeField]
	private int m_Level; //Field offset: 0x0

	public int level
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public T override
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public bool useOverride
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public ScalableSettingValue`1() { }

	public void CopyTo(ScalableSettingValue<T> target) { }

	public int get_level() { }

	public T get_override() { }

	public bool get_useOverride() { }

	public void set_level(int value) { }

	public void set_override(T value) { }

	public void set_useOverride(bool value) { }

	public T Value(ScalableSetting<T> source) { }

}

