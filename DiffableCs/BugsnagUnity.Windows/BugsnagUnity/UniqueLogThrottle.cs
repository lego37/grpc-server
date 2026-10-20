namespace BugsnagUnity;

public class UniqueLogThrottle
{
	private class UnityLogMessageEqualityComparer : EqualityComparer<UnityLogMessage>
	{

		public UnityLogMessageEqualityComparer() { }

		public virtual bool Equals(UnityLogMessage x, UnityLogMessage y) { }

		public virtual int GetHashCode(UnityLogMessage obj) { }

	}

	private readonly object _lock; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Dictionary<UnityLogMessage, Int32> <Counter>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private double <FlushAt>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Configuration <Configuration>k__BackingField; //Field offset: 0x28

	private Configuration Configuration
	{
		[CompilerGenerated]
		private get { } //Length: 5
	}

	private Dictionary<UnityLogMessage, Int32> Counter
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

	private double UniqueLogsTimePeriod
	{
		private get { } //Length: 103
	}

	public UniqueLogThrottle(Configuration configuration) { }

	private void EnsureFlushTimeIsSet() { }

	[CompilerGenerated]
	private Configuration get_Configuration() { }

	[CompilerGenerated]
	private Dictionary<UnityLogMessage, Int32> get_Counter() { }

	[CompilerGenerated]
	private double get_FlushAt() { }

	private double get_UniqueLogsTimePeriod() { }

	[CompilerGenerated]
	private void set_FlushAt(double value) { }

	public bool ShouldSend(UnityLogMessage unityLogMessage) { }

}

