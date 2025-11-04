namespace BugsnagUnity;

public class BugsnagAutoInit
{

	public BugsnagAutoInit() { }

	private static string FindDotnetApiCompatibility() { }

	private static string FindDotnetScriptingRuntime() { }

	private static string FindScriptingBackend() { }

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::BeforeSceneLoad (1))]
	private static void OnBeforeSceneLoadRuntimeMethod() { }

}

