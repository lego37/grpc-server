namespace BugsnagUnity.Payload;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1}])]
[NullableContext(1)]
internal class SessionEvents : Dictionary<String, Int32>
{
	private readonly object _handledLock; //Field offset: 0x50
	private readonly object _unhandledLock; //Field offset: 0x58

	internal int Handled
	{
		internal get { } //Length: 86
	}

	internal int Unhandled
	{
		internal get { } //Length: 86
	}

	internal SessionEvents(int handled, int unhandled) { }

	internal int get_Handled() { }

	internal int get_Unhandled() { }

	internal void IncrementHandledCount() { }

	internal void IncrementUnhandledCount() { }

}

