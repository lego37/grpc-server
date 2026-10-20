namespace Doozy.Runtime.UIManager.Input;

public static class InputStream
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static UnityAction<Signal> <>9__36_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <Start>b__36_0(Signal signal) { }

	}

	public const string k_StreamCategory = "Input"; //Field offset: 0x0
	public const string k_StreamName = "InputStream"; //Field offset: 0x0
	[ClearOnReload]
	private static SignalStream s_stream; //Field offset: 0x0
	public const string k_NavigateStreamCategory = "Navigate"; //Field offset: 0x0
	public const string k_NavigateLeft = "Left"; //Field offset: 0x0
	public const string k_NavigateRight = "Right"; //Field offset: 0x0
	public const string k_NavigateUp = "Up"; //Field offset: 0x0
	public const string k_NavigateDown = "Down"; //Field offset: 0x0
	public const string k_CustomInputActionStreamCategory = "CustomInputAction"; //Field offset: 0x0
	[ClearOnReload]
	private static SignalStream s_navigateLeftStream; //Field offset: 0x8
	[ClearOnReload]
	private static SignalStream s_navigateRightStream; //Field offset: 0x10
	[ClearOnReload]
	private static SignalStream s_navigateUpStream; //Field offset: 0x18
	[ClearOnReload]
	private static SignalStream s_navigateDownStream; //Field offset: 0x20
	[ClearOnReload]
	private static Dictionary<String, SignalStream> s_customInputActionSignalStreams; //Field offset: 0x28
	[CompilerGenerated]
	private static SignalReceiver <inputStreamReceiver>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private static bool <connected>k__BackingField; //Field offset: 0x38

	private static bool connected
	{
		[CompilerGenerated]
		private get { } //Length: 60
		[CompilerGenerated]
		private set { } //Length: 65
	}

	private static Dictionary<String, SignalStream> customInputActionSignalStreams
	{
		private get { } //Length: 254
	}

	[ClearOnReload]
	private static SignalReceiver inputStreamReceiver
	{
		[CompilerGenerated]
		private get { } //Length: 60
		[CompilerGenerated]
		private set { } //Length: 151
	}

	public static SignalStream navigateDownStream
	{
		 get { } //Length: 266
	}

	public static SignalStream navigateLeftStream
	{
		 get { } //Length: 266
	}

	public static SignalStream navigateRightStream
	{
		 get { } //Length: 266
	}

	public static SignalStream navigateUpStream
	{
		 get { } //Length: 266
	}

	public static SignalStream stream
	{
		 get { } //Length: 265
	}

	private static void ConnectToInputStream() { }

	private static void CustomInputAction(InputSignalData data) { }

	private static void DisconnectFromInputStream() { }

	[CompilerGenerated]
	private static bool get_connected() { }

	private static Dictionary<String, SignalStream> get_customInputActionSignalStreams() { }

	[CompilerGenerated]
	private static SignalReceiver get_inputStreamReceiver() { }

	public static SignalStream get_navigateDownStream() { }

	public static SignalStream get_navigateLeftStream() { }

	public static SignalStream get_navigateRightStream() { }

	public static SignalStream get_navigateUpStream() { }

	public static SignalStream get_stream() { }

	private static void Navigate(InputSignalData data) { }

	[CompilerGenerated]
	private static void set_connected(bool value) { }

	[CompilerGenerated]
	private static void set_inputStreamReceiver(SignalReceiver value) { }

	public static void Start() { }

	public static void Stop() { }

}

