namespace BugsnagUnity;

public class MaximumLogTypeCounter
{
	[CompilerGenerated]
	private readonly Configuration <Configuration>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Dictionary<LogType, Int32> <CurrentCounts>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private double <FlushAt>k__BackingField; //Field offset: 0x20
	private readonly object _lock; //Field offset: 0x28

	private Configuration Configuration
	{
		[CompilerGenerated]
		private get { } //Length: 5
	}

	private Dictionary<LogType, Int32> CurrentCounts
	{
		[CompilerGenerated]
		private get { } //Length: 5
	}

	private double FlushAt
	{
		[CompilerGenerated]
		private get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	private double MaximumLogsTimePeriod
	{
		private get { } //Length: 103
	}

	private Dictionary<LogType, Int32> MaximumTypePerTimePeriod
	{
		private get { } //Length: 30
	}

	public MaximumLogTypeCounter(Configuration configuration) { }

	private void EnsureFlushTimeIsSet() { }

	[CompilerGenerated]
	private Configuration get_Configuration() { }

	[CompilerGenerated]
	private Dictionary<LogType, Int32> get_CurrentCounts() { }

	[CompilerGenerated]
	private double get_FlushAt() { }

	private double get_MaximumLogsTimePeriod() { }

	private Dictionary<LogType, Int32> get_MaximumTypePerTimePeriod() { }

	[CompilerGenerated]
	private void set_FlushAt(double value) { }

	public bool ShouldSend(UnityLogMessage unityLogMessage) { }

}

