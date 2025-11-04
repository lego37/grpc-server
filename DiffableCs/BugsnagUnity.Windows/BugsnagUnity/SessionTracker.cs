namespace BugsnagUnity;

internal class SessionTracker : ISessionTracker
{
	[CompilerGenerated]
	private readonly Client <Client>k__BackingField; //Field offset: 0x10
	private Session _currentSession; //Field offset: 0x18

	private Client Client
	{
		[CompilerGenerated]
		private get { } //Length: 5
	}

	public private override Session CurrentSession
	{
		 get { } //Length: 7
		private set { } //Length: 82
	}

	internal SessionTracker(Client client) { }

	public override void AddException(Report report) { }

	[CompilerGenerated]
	private Client get_Client() { }

	public override Session get_CurrentSession() { }

	private Session GetCurrentSession() { }

	private void PauseManagedSession() { }

	public override void PauseSession() { }

	private bool ResumeManagedSession() { }

	public override bool ResumeSession() { }

	private void set_CurrentSession(Session value) { }

	private bool ShouldManageSessions() { }

	public override void StartManagedSession() { }

	public override void StartSession() { }

}

