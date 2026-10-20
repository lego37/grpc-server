namespace Uncapped.UI.Doozy.Runtime.Bindy;

[Extension]
public static class ConnectionTypeExtensions
{

	[Extension]
	public static bool CanReceive(ConnectionType connectionType) { }

	[Extension]
	public static bool CanSend(ConnectionType connectionType) { }

	[Extension]
	public static bool IsCompatibleWith(ConnectionType connectionType, PropertyInfo propertyInfo) { }

	[Extension]
	public static bool IsCompatibleWith(ConnectionType connectionType, FieldInfo fieldInfo) { }

}

