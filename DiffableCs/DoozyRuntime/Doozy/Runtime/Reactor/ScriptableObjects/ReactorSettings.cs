namespace Doozy.Runtime.Reactor.ScriptableObjects;

public class ReactorSettings : SingletonRuntimeScriptableObject<ReactorSettings>
{
	private const float FPS_FREQUENCY_MODIFIER = 1,001; //Field offset: 0x0
	private const int MIN_FPS = 1; //Field offset: 0x0
	public FPS EditorFPS; //Field offset: 0x18
	public int CustomEditorFPS; //Field offset: 0x1C
	public FPS RuntimeFPS; //Field offset: 0x20
	public int CustomRuntimeFPS; //Field offset: 0x24

	public static int editorFPS
	{
		 get { } //Length: 116
	}

	public static int runtimeFPS
	{
		 get { } //Length: 116
	}

	public ReactorSettings() { }

	[RestoreData("ReactorSettings")]
	public static ReactorSettings Get() { }

	public static int get_editorFPS() { }

	public static int get_runtimeFPS() { }

	public static float GetEditorTickInterval() { }

	private static int GetFPS(FPS fps, int customTickInterval) { }

	public static float GetRuntimeTickInterval() { }

	public static float GetTickInterval(int fps) { }

}

