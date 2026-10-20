namespace Uncapped;

[AttributeUsage(384)]
[Conditional("UNITY_EDITOR")]
public class EnumerableTypeSelectorAttribute : Attribute
{
	[CompilerGenerated]
	private readonly string <TypeEnumerableGetter>k__BackingField; //Field offset: 0x10

	public string TypeEnumerableGetter
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public EnumerableTypeSelectorAttribute(string typeEnumerableGetter) { }

	[CompilerGenerated]
	public string get_TypeEnumerableGetter() { }

}

