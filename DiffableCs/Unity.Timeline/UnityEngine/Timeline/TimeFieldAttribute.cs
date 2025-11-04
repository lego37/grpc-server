namespace UnityEngine.Timeline;

internal class TimeFieldAttribute : PropertyAttribute
{
	internal enum UseEditMode
	{
		None = 0,
		ApplyEditMode = 1,
	}

	[CompilerGenerated]
	private readonly UseEditMode <useEditMode>k__BackingField; //Field offset: 0x10

	public UseEditMode useEditMode
	{
		[CompilerGenerated]
		 get { } //Length: 112
	}

	public TimeFieldAttribute(UseEditMode useEditMode = 1) { }

	[CompilerGenerated]
	public UseEditMode get_useEditMode() { }

}

