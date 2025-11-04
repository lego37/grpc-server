namespace Uncapped;

public class NavigationStack
{
	private List<INavigationStackable> _navigationStack; //Field offset: 0x10
	public Action<Int32> NavigationStackCountChanged; //Field offset: 0x18
	[CompilerGenerated]
	private SignalReceiver <Receiver>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private SignalStream <Stream>k__BackingField; //Field offset: 0x28
	private SignalRouter _signalRouter; //Field offset: 0x30

	public bool IsStackEmpty
	{
		 get { } //Length: 69
	}

	private SignalReceiver Receiver
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	private SignalStream Stream
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public NavigationStack() { }

	public void Add(INavigationStackable stackable) { }

	public void Clear() { }

	public bool get_IsStackEmpty() { }

	[CompilerGenerated]
	private SignalReceiver get_Receiver() { }

	[CompilerGenerated]
	private SignalStream get_Stream() { }

	public void Init(SignalRouter signalRouter) { }

	private void OnCancel(Signal signal) { }

	public void OnRelease(INavigationStackable stackable) { }

	[CompilerGenerated]
	private void set_Receiver(SignalReceiver value) { }

	[CompilerGenerated]
	private void set_Stream(SignalStream value) { }

}

