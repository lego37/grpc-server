namespace BugsnagUnity.Payload;

[Nullable(0)]
[NullableContext(1)]
public class AppWithState : App, IAppWithState, IApp
{
	private const string DURATION_KEY = "duration"; //Field offset: 0x0
	private const string DURATION_IN_FOREGROUND_KEY = "durationInForeground"; //Field offset: 0x0
	private const string IN_FOREGROUND_KEY = "inForeground"; //Field offset: 0x0
	private const string IS_LAUNCHING_KEY = "isLaunching"; //Field offset: 0x0

	public override Nullable<TimeSpan> Duration
	{
		 get { } //Length: 448
		 set { } //Length: 363
	}

	public override Nullable<TimeSpan> DurationInForeground
	{
		 get { } //Length: 448
		 set { } //Length: 363
	}

	public override Nullable<Boolean> InForeground
	{
		 get { } //Length: 246
		 set { } //Length: 173
	}

	public override Nullable<Boolean> IsLaunching
	{
		 get { } //Length: 246
		 set { } //Length: 173
	}

	internal AppWithState(Dictionary<String, Object> cachedData) { }

	internal AppWithState(Configuration configuration) { }

	public override Nullable<TimeSpan> get_Duration() { }

	public override Nullable<TimeSpan> get_DurationInForeground() { }

	public override Nullable<Boolean> get_InForeground() { }

	public override Nullable<Boolean> get_IsLaunching() { }

	public override void set_Duration(Nullable<TimeSpan> value) { }

	public override void set_DurationInForeground(Nullable<TimeSpan> value) { }

	public override void set_InForeground(Nullable<Boolean> value) { }

	public override void set_IsLaunching(Nullable<Boolean> value) { }

}

