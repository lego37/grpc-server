namespace Doozy.Runtime.Mody;

[Extension]
public static class ModyModuleExtensions
{

	[Extension]
	public static T AddAction(T target, ModyAction action) { }

	[Extension]
	public static T RemoveAction(T target, ModyAction action) { }

	[Extension]
	public static T RemoveAction(T target, string actionName) { }

	[Extension]
	public static T SetName(T target, string value) { }

}

