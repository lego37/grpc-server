namespace Grpc.Core;

[AttributeUsage(AttributeTargets::Class (4), AllowMultiple = False, Inherited = True)]
public class BindServiceMethodAttribute : Attribute
{
	private const DynamicallyAccessedMemberTypes ServiceBinderAccessibility = 24; //Field offset: 0x0
	[CompilerGenerated]
	private readonly Type <BindType>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly string <BindMethodName>k__BackingField; //Field offset: 0x18

	public string BindMethodName
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[DynamicallyAccessedMembers(24)]
	public Type BindType
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BindServiceMethodAttribute(Type bindType, string bindMethodName) { }

	[CompilerGenerated]
	public string get_BindMethodName() { }

	[CompilerGenerated]
	public Type get_BindType() { }

}

