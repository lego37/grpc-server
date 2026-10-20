namespace Steamworks.Data;

public struct Achievement
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass14_0
	{
		public string ident; //Field offset: 0x10
		public int i; //Field offset: 0x18
		public bool gotCallback; //Field offset: 0x1C

		public <>c__DisplayClass14_0() { }

		internal void <GetIconAsync>g__f|0(string x, int icon) { }

	}

	[CompilerGenerated]
	private struct <GetIconAsync>d__14 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Nullable`1<Image>> <>t__builder; //Field offset: 0x8
		public Achievement <>4__this; //Field offset: 0x20
		public int timeout; //Field offset: 0x28
		private <>c__DisplayClass14_0 <>8__1; //Field offset: 0x30
		private int <waited>5__2; //Field offset: 0x38
		private TaskAwaiter <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	internal string Value; //Field offset: 0x0

	public string Description
	{
		 get { } //Length: 85
	}

	public float GlobalUnlocked
	{
		 get { } //Length: 238
	}

	public string Identifier
	{
		 get { } //Length: 4
	}

	public string Name
	{
		 get { } //Length: 85
	}

	public bool State
	{
		 get { } //Length: 203
	}

	public Nullable<DateTime> UnlockTime
	{
		 get { } //Length: 451
	}

	public Achievement(string name) { }

	public bool Clear() { }

	public string get_Description() { }

	public float get_GlobalUnlocked() { }

	public string get_Identifier() { }

	public string get_Name() { }

	public bool get_State() { }

	public Nullable<DateTime> get_UnlockTime() { }

	public Nullable<Image> GetIcon() { }

	[AsyncStateMachine(typeof(<GetIconAsync>d__14))]
	public Task<Nullable`1<Image>> GetIconAsync(int timeout = 5000) { }

	public virtual string ToString() { }

	public bool Trigger(bool apply = true) { }

}

