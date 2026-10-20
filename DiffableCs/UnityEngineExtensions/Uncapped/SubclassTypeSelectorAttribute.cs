namespace Uncapped;

[AttributeUsage(384)]
[Conditional("UNITY_EDITOR")]
public class SubclassTypeSelectorAttribute : Attribute
{
	[CompilerGenerated]
	private readonly Type <ParentClassType>k__BackingField; //Field offset: 0x10

	public Type ParentClassType
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public SubclassTypeSelectorAttribute(Type parentClassType) { }

	[CompilerGenerated]
	public Type get_ParentClassType() { }

}

