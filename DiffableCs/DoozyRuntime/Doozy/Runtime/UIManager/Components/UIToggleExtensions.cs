namespace Doozy.Runtime.UIManager.Components;

[Extension]
public static class UIToggleExtensions
{

	[Extension]
	public static T Lock(T target) { }

	[Extension]
	public static T SetIsOn(T target, bool newValue, bool animateChange = true, bool triggerValueChanged = true) { }

	[Extension]
	public static T Unlock(T target) { }

}

