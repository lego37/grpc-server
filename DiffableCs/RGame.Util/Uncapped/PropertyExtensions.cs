namespace Uncapped;

[Extension]
public static class PropertyExtensions
{

	[Extension]
	public static bool SetProperty(ref T backingValue, T newValue, Action onPropertyChanged = null) { }

	public static bool SetReferenceProperty(ref T backingValue, T newValue, Action onValueChanged = null) { }

}

