namespace BugsnagUnity.Payload;

internal class NotifierInfo : Dictionary<String, String>
{
	internal const string NotifierName = "Unity Bugsnag Notifier"; //Field offset: 0x0
	internal static string NotifierVersion; //Field offset: 0x0
	internal const string NotifierUrl = "https://github.com/bugsnag/bugsnag-unity"; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly NotifierInfo <Instance>k__BackingField; //Field offset: 0x8

	internal static NotifierInfo Instance
	{
		[CompilerGenerated]
		internal get { } //Length: 84
	}

	private static NotifierInfo() { }

	public NotifierInfo() { }

	[CompilerGenerated]
	internal static NotifierInfo get_Instance() { }

}

