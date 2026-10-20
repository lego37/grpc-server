namespace Doozy.Runtime.Mody;

[Extension]
public static class ModyActionExtensions
{

	[Extension]
	public static T SetBehaviour(T target, MonoBehaviour behaviour) { }

	[Extension]
	public static T SetCooldown(T target, float value) { }

	[Extension]
	public static T SetDuration(T target, float value) { }

	[Extension]
	public static T SetEnabled(T target, bool value) { }

	[Extension]
	public static T SetStartDelay(T target, float value) { }

	[Extension]
	public static T SetStopAllActionsOnStart(T target, bool value) { }

	[Extension]
	public static T SetTimescaleIndependent(T target, bool value) { }

}

