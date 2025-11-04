namespace Uncapped.UI.Doozy.Runtime.Bindy;

[Extension]
public static class BindyValueExtensions
{

	public static bool AreEquivalent(BindyValue a, BindyValue b) { }

	[Extension]
	public static BindyValue Clone(BindyValue source) { }

	public static VariableType DetermineVariableType(Type type, string variableName) { }

	[Extension]
	public static string GetBindingError(BindyValue bindyValue) { }

	[Extension]
	public static bool IsValidEx(BindyValue bindyValue, ref string errorMessage) { }

	[Extension]
	public static bool IsValidEx(BindyValue bindyValue) { }

	[Extension]
	public static bool IsVariableBindable(BindyValue bindyValue) { }

}

