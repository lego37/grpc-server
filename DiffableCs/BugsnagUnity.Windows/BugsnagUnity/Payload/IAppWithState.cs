namespace BugsnagUnity.Payload;

public interface IAppWithState : IApp
{

	public Nullable<TimeSpan> Duration
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public Nullable<TimeSpan> DurationInForeground
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public Nullable<Boolean> InForeground
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public Nullable<Boolean> IsLaunching
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public Nullable<TimeSpan> get_Duration() { }

	public Nullable<TimeSpan> get_DurationInForeground() { }

	public Nullable<Boolean> get_InForeground() { }

	public Nullable<Boolean> get_IsLaunching() { }

	public void set_Duration(Nullable<TimeSpan> value) { }

	public void set_DurationInForeground(Nullable<TimeSpan> value) { }

	public void set_InForeground(Nullable<Boolean> value) { }

	public void set_IsLaunching(Nullable<Boolean> value) { }

}

