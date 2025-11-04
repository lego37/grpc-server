namespace BugsnagUnity;

public class UnityLogMessage
{
	[CompilerGenerated]
	private readonly string <Condition>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly string <StackTrace>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly LogType <Type>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly double <CreatedAt>k__BackingField; //Field offset: 0x28

	public string Condition
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public double CreatedAt
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public string StackTrace
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public LogType Type
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public UnityLogMessage(string condition, string stackTrace, LogType type) { }

	public UnityLogMessage(Exception exception) { }

	[CompilerGenerated]
	public string get_Condition() { }

	[CompilerGenerated]
	public double get_CreatedAt() { }

	[CompilerGenerated]
	public string get_StackTrace() { }

	[CompilerGenerated]
	public LogType get_Type() { }

}

