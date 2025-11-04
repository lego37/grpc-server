namespace Doozy.Runtime.Reactor.Reflection.Internal;

public abstract class MetaReflectedValue : ReflectedValue
{

	public T value
	{
		 get { } //Length: 19
		 set { } //Length: 20
	}

	protected MetaReflectedValue`1() { }

	[CompilerGenerated]
	private bool <IsValid>b__6_0(PropertyInfo p) { }

	[CompilerGenerated]
	private bool <IsValid>b__6_1(FieldInfo f) { }

	public T get_value() { }

	public virtual List<KeyValuePair`2<String, UnityAction>> GetSearchMenuItems() { }

	public T GetValue() { }

	public virtual bool Initialize() { }

	public virtual bool IsValid() { }

	public void set_value(T value) { }

	public void SetValue(T newValue) { }

}

