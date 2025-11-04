namespace BugsnagUnity.Payload;

[Nullable(0)]
[NullableContext(2)]
public class Session : PayloadContainer, ISession
{
	[Nullable(1)]
	private const string ID_KEY = "id"; //Field offset: 0x0
	[Nullable(1)]
	private const string STARTED_AT_KEY = "startedAt"; //Field offset: 0x0
	[Nullable(1)]
	private const string EVENTS_KEY = "events"; //Field offset: 0x0
	[CompilerGenerated]
	private IApp <App>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private IDevice <Device>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private User <User>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private bool <Stopped>k__BackingField; //Field offset: 0x30

	public override IApp App
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 82
	}

	public override IDevice Device
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 82
	}

	[Nullable(1)]
	internal SessionEvents Events
	{
		[NullableContext(1)]
		internal get { } //Length: 147
		[NullableContext(1)]
		internal set { } //Length: 131
	}

	public override string Id
	{
		 get { } //Length: 117
		 set { } //Length: 131
	}

	public override Nullable<DateTimeOffset> StartedAt
	{
		 get { } //Length: 257
		 set { } //Length: 187
	}

	internal bool Stopped
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 4
	}

	internal User User
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 82
	}

	[NullableContext(1)]
	internal Session(string providedGuid, DateTimeOffset startedAt, int handled, int unhandled) { }

	internal Session(Nullable<DateTimeOffset> startedAt, int handled, int unhandled) { }

	internal Session() { }

	[NullableContext(1)]
	internal void AddException(Report report) { }

	[NullableContext(1)]
	internal Session Copy() { }

	[CompilerGenerated]
	public override IApp get_App() { }

	[CompilerGenerated]
	public override IDevice get_Device() { }

	[NullableContext(1)]
	internal SessionEvents get_Events() { }

	public override string get_Id() { }

	public override Nullable<DateTimeOffset> get_StartedAt() { }

	[CompilerGenerated]
	internal bool get_Stopped() { }

	[CompilerGenerated]
	internal User get_User() { }

	[NullableContext(1)]
	public override IUser GetUser() { }

	internal int HandledCount() { }

	[CompilerGenerated]
	public override void set_App(IApp value) { }

	[CompilerGenerated]
	public override void set_Device(IDevice value) { }

	[NullableContext(1)]
	internal void set_Events(SessionEvents value) { }

	public override void set_Id(string value) { }

	public override void set_StartedAt(Nullable<DateTimeOffset> value) { }

	[CompilerGenerated]
	internal void set_Stopped(bool value) { }

	[CompilerGenerated]
	internal void set_User(User value) { }

	[NullableContext(1)]
	public override void SetUser(string id, string email, string name) { }

	internal int UnhandledCount() { }

}

