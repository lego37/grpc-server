namespace System.Reflection;

public interface IReflect
{

	public FieldInfo[] GetFields(BindingFlags bindingAttr) { }

	public PropertyInfo[] GetProperties(BindingFlags bindingAttr) { }

}

