namespace Doozy.Runtime.Signals;

public static class SignalsService
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass19_0
	{
		public string streamCategory; //Field offset: 0x10
		public string streamName; //Field offset: 0x18
		public Func<SignalStream, Boolean> <>9__0; //Field offset: 0x20
		public Func<SignalStream, Boolean> <>9__1; //Field offset: 0x28

		public <>c__DisplayClass19_0() { }

		internal bool <GetStream>b__0(SignalStream s) { }

		internal bool <GetStream>b__1(SignalStream s) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass21_0
	{
		public string streamCategory; //Field offset: 0x10
		public string streamName; //Field offset: 0x18

		public <>c__DisplayClass21_0() { }

		internal bool <FindStream>b__0(SignalStream s) { }

		internal bool <FindStream>b__1(SignalStream s) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass9_0
	{
		public SignalStream stream; //Field offset: 0x10

		public <>c__DisplayClass9_0() { }

		internal bool <GetProvider>b__0(ISignalProvider provider) { }

	}

	public static readonly List<ISignalProvider> Providers; //Field offset: 0x0
	public const string k_TypeCategory = "Type"; //Field offset: 0x0
	public static UnityAction<ISignalProvider> OnProviderAdded; //Field offset: 0x8
	public static UnityAction<ISignalProvider> OnProviderRemoved; //Field offset: 0x10
	public static readonly Dictionary<Guid, SignalStream> Streams; //Field offset: 0x18
	public static UnityAction<SignalStream> OnStreamAdded; //Field offset: 0x20
	public static UnityAction<SignalStream> OnStreamRemoved; //Field offset: 0x28
	public static UnityAction<Signal> OnSignal; //Field offset: 0x30

	private static SignalsService() { }

	internal static ISignalProvider AddProvider(ISignalProvider provider) { }

	internal static SignalStream AddStream(SignalStream stream) { }

	public static void CloseStream(ISignalProvider provider) { }

	public static void CloseStream(SignalStream stream) { }

	public static SignalStream FindStream(string streamCategory, string streamName) { }

	public static SignalStream FindStream(Guid streamKey) { }

	internal static Guid GetNewStreamKey() { }

	public static ISignalProvider GetProvider(ProviderId providerId, GameObject signalSource) { }

	public static ISignalProvider GetProvider(ProviderType providerType, string providerCategory, string providerName, GameObject signalSource) { }

	public static ISignalProvider GetProvider(SignalStream stream) { }

	public static SignalStream GetStream() { }

	public static SignalStream GetStream(string streamCategory, string streamName) { }

	public static SignalStream GetTypeStream(string typeName) { }

	[ExecuteOnReload]
	private static void OnReload() { }

	internal static void RemoveNullProviders() { }

	internal static void RemoveProvider(ISignalProvider provider) { }

	internal static void RemoveStream(SignalStream stream) { }

	public static bool SendSignal(SignalStream stream, T signalValue, SignalProvider signalProvider, string message = "") { }

	public static bool SendSignal(SignalStream stream, T signalValue, GameObject signalSource, string message = "") { }

	public static bool SendSignal(SignalStream stream, T signalValue, string message = "") { }

	public static bool SendSignal(SignalStream stream, object signalSender, string message = "") { }

	public static bool SendSignal(SignalStream stream, SignalProvider signalProvider, string message = "") { }

	public static bool SendSignal(SignalStream stream, GameObject signalSource, string message = "") { }

	public static bool SendSignal(SignalStream stream, string message = "") { }

	public static bool SendSignal(Guid streamKey, T signalValue, object signalSender, string message = "") { }

	public static bool SendSignal(Guid streamKey, T signalValue, SignalProvider signalProvider, string message = "") { }

	public static bool SendSignal(Guid streamKey, T signalValue, GameObject signalSource, string message = "") { }

	public static bool SendSignal(Guid streamKey, T signalValue, string message = "") { }

	public static bool SendSignal(Guid streamKey, object signalSender, string message = "") { }

	public static bool SendSignal(Guid streamKey, GameObject signalSource, string message = "") { }

	public static bool SendSignal(Guid streamKey, string message = "") { }

	public static bool SendSignal(string streamCategory, string streamName, T signalValue, object signalSender, string message = "") { }

	public static bool SendSignal(string streamCategory, string streamName, T signalValue, SignalProvider signalProvider, string message = "") { }

	public static bool SendSignal(string streamCategory, string streamName, T signalValue, GameObject signalSource, string message = "") { }

	public static bool SendSignal(string streamCategory, string streamName, T signalValue, string message = "") { }

	public static bool SendSignal(SignalStream stream, T signalValue, object signalSender, string message = "") { }

	public static bool SendSignal(string streamCategory, string streamName, SignalProvider signalProvider, string message = "") { }

	public static bool SendSignal(string streamCategory, string streamName, GameObject signalSource, string message = "") { }

	public static bool SendSignal(string streamCategory, string streamName, string message = "") { }

	public static bool SendSignal(Guid streamKey, SignalProvider signalProvider, string message = "") { }

	public static bool SendSignal(string streamCategory, string streamName, object signalSender, string message = "") { }

}

