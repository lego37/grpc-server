namespace Animancer.FSM;

[Extension]
[HelpURL("https://kybernetik.com.au/animancer/api/Animancer.FSM/StateExtensions")]
public static class StateExtensions
{
	public const string APIDocumentationURL = "https://kybernetik.com.au/animancer/api/Animancer.FSM/"; //Field offset: 0x0

	[Extension]
	public static void ForceEnterState(TState state) { }

	[Extension]
	public static TState GetNextState(TState state) { }

	[Extension]
	public static TState GetPreviousState(TState state) { }

	[Extension]
	public static bool IsCurrentState(TState state) { }

	[Extension]
	public static bool TryEnterState(TState state) { }

	[Extension]
	public static bool TryReEnterState(TState state) { }

}

