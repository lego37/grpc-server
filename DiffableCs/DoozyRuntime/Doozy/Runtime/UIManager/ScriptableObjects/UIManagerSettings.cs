namespace Doozy.Runtime.UIManager.ScriptableObjects;

public class UIManagerSettings : SingletonRuntimeScriptableObject<UIManagerSettings>
{
	public bool UseOrientationDetection; //Field offset: 0x18

	public UIManagerSettings() { }

	[RestoreData("UIManagerSettings")]
	public static UIManagerSettings Get() { }

}

