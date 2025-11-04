namespace UnityEngine.VFX;

[AttributeUsage(AttributeTargets::Struct (8), AllowMultiple = False)]
public class VFXTypeAttribute : Attribute
{
	[Flags]
	internal enum Usage
	{
		Default = 1,
		GraphicsBuffer = 2,
		ExcludeFromProperty = 4,
	}

	[CompilerGenerated]
	private Usage <usages>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private string <name>k__BackingField; //Field offset: 0x18

	internal string name
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	internal Usage usages
	{
		[CompilerGenerated]
		internal get { } //Length: 112
		[CompilerGenerated]
		private set { } //Length: 876
	}

	public VFXTypeAttribute(Usage usages = 1, string name = null) { }

	[CompilerGenerated]
	internal string get_name() { }

	[CompilerGenerated]
	internal Usage get_usages() { }

	[CompilerGenerated]
	private void set_name(string value) { }

	[CompilerGenerated]
	private void set_usages(Usage value) { }

}

