namespace System.Reflection;

public abstract class TypeInfo : Type, IReflectableType
{
	private const BindingFlags DeclaredOnlyLookup = 62; //Field offset: 0x0

	public override IEnumerable<ConstructorInfo> DeclaredConstructors
	{
		 get { } //Length: 25
	}

	public override IEnumerable<FieldInfo> DeclaredFields
	{
		 get { } //Length: 25
	}

	public override IEnumerable<Type> ImplementedInterfaces
	{
		 get { } //Length: 20
	}

	protected TypeInfo() { }

	public override Type AsType() { }

	public override IEnumerable<ConstructorInfo> get_DeclaredConstructors() { }

	public override IEnumerable<FieldInfo> get_DeclaredFields() { }

	public override IEnumerable<Type> get_ImplementedInterfaces() { }

	public override MethodInfo GetDeclaredMethod(string name) { }

	public override PropertyInfo GetDeclaredProperty(string name) { }

	public override bool IsAssignableFrom(TypeInfo typeInfo) { }

	private override TypeInfo System.Reflection.IReflectableType.GetTypeInfo() { }

}

