namespace Doozy.Runtime.Signals;

public abstract class MultiSignalsReceiver
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c<T> <>9; //Field offset: 0x0
		public static Func<SignalReceiver, Boolean> <>9__3_0; //Field offset: 0x0
		public static Func<SignalReceiver, Boolean> <>9__3_1; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal bool <get_isConnected>b__3_0(SignalReceiver receiver) { }

		internal bool <get_isConnected>b__3_1(SignalReceiver receiver) { }

	}

	public List<T> SignalsReceivers; //Field offset: 0x0

	public bool isConnected
	{
		 get { } //Length: 874
	}

	protected MultiSignalsReceiver`1() { }

	public override void ConnectReceivers() { }

	public override void DisconnectReceivers() { }

	public bool get_isConnected() { }

	protected abstract void OnSignal(Signal signal) { }

}

