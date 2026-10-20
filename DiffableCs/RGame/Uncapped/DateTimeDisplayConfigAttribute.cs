namespace Uncapped;

[AttributeUsage(388, AllowMultiple = False, Inherited = True)]
public class DateTimeDisplayConfigAttribute : Attribute
{
	[CompilerGenerated]
	private EditorTimeConfigurationForDateTime <TimeManagement>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private bool <ShowTimeZone>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private string <OriginzationTimeZone>k__BackingField; //Field offset: 0x18

	public string OriginzationTimeZone
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 82
	}

	public bool ShowTimeZone
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public EditorTimeConfigurationForDateTime TimeManagement
	{
		[CompilerGenerated]
		 get { } //Length: 112
		[CompilerGenerated]
		 set { } //Length: 876
	}

	public DateTimeDisplayConfigAttribute() { }

	[CompilerGenerated]
	public string get_OriginzationTimeZone() { }

	[CompilerGenerated]
	public bool get_ShowTimeZone() { }

	[CompilerGenerated]
	public EditorTimeConfigurationForDateTime get_TimeManagement() { }

	[CompilerGenerated]
	public void set_OriginzationTimeZone(string value) { }

	[CompilerGenerated]
	public void set_ShowTimeZone(bool value) { }

	[CompilerGenerated]
	public void set_TimeManagement(EditorTimeConfigurationForDateTime value) { }

}

