namespace Doozy.Runtime.Signals;

[Extension]
public static class SignalExtensions
{

	[Extension]
	internal static T Reset(T target) { }

	[Extension]
	internal static T SetMessage(T target, string message) { }

	[Extension]
	internal static T SetSignalProvider(T target, SignalProvider signalProvider) { }

	[Extension]
	internal static T SetSignalSender(T target, object signalSender) { }

	[Extension]
	internal static T SetSignalSource(T target, GameObject sourceGameObject) { }

	[Extension]
	internal static T SetStream(T target, SignalStream stream) { }

	[Extension]
	internal static T SetTimestamp(T target) { }

	[Extension]
	internal static T SetValueType(T target, bool hasValue = false, Type valueType = null) { }

}

