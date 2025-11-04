namespace Doozy.Runtime.Signals;

[Extension]
public static class SignalReceiverExtensions
{

	[Extension]
	public static T AddOnSignalCallback(T target, UnityAction<Signal> callback) { }

	[Extension]
	public static T ClearOnSignalCallback(T target) { }

	[Extension]
	public static T RemoveOnSignalCallback(T target, UnityAction<Signal> callback) { }

	[Extension]
	public static T SetOnSignalCallback(T target, UnityAction<Signal> callback) { }

	[Extension]
	public static T SetProviderId(T target, ProviderId providerId, bool updateStreamConnection = true) { }

	[Extension]
	public static T SetProviderReference(T target, SignalProvider providerReference, bool updateStreamConnection = true) { }

	[Extension]
	public static T SetSignalSource(T target, GameObject signalSource) { }

	[Extension]
	public static T SetStreamConnection(T target, StreamConnection streamConnection) { }

	[Extension]
	public static T SetStreamId(T target, StreamId streamId, bool updateStreamConnection = true) { }

	[Extension]
	public static T SetStreamId(T target, string category, string name, bool updateStreamConnection = true) { }

}

