namespace Animancer;

[AttributeUsage(AttributeTargets::Field (256))]
[Conditional("UNITY_EDITOR")]
public class DefaultValueAttribute : Attribute
{
	[CompilerGenerated]
	private object <Primary>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private object <Secondary>k__BackingField; //Field offset: 0x18

	public override object Primary
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 82
	}

	public override object Secondary
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 82
	}

	public DefaultValueAttribute(object primary, object secondary = null) { }

	protected DefaultValueAttribute() { }

	[CompilerGenerated]
	public override object get_Primary() { }

	[CompilerGenerated]
	public override object get_Secondary() { }

	[CompilerGenerated]
	protected override void set_Primary(object value) { }

	[CompilerGenerated]
	protected override void set_Secondary(object value) { }

}

