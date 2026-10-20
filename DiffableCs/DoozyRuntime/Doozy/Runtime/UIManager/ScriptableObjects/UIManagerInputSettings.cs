namespace Doozy.Runtime.UIManager.ScriptableObjects;

public class UIManagerInputSettings : SingletonRuntimeScriptableObject<UIManagerInputSettings>
{
	public const InputHandling k_InputHandling = 0; //Field offset: 0x0
	public const int k_LifeTheUniverseAndEverything = 42; //Field offset: 0x0
	public const float k_BackButtonCooldown = 0,1; //Field offset: 0x0
	[SerializeField]
	private int DefaultPlayerIndex; //Field offset: 0x18
	[SerializeField]
	private bool MultiplayerMode; //Field offset: 0x1C
	[SerializeField]
	private float BackButtonCooldown; //Field offset: 0x20
	[SerializeField]
	private bool SubmitTriggersPointerClick; //Field offset: 0x24
	[SerializeField]
	private string BackButtonVirtualButtonName; //Field offset: 0x28

	public float backButtonCooldown
	{
		 get { } //Length: 6
		 set { } //Length: 6
	}

	public string backButtonVirtualButtonName
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	public int defaultPlayerIndex
	{
		 get { } //Length: 4
	}

	public bool multiplayerMode
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public bool submitTriggersPointerClick
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public UIManagerInputSettings() { }

	[RestoreData("UIManagerInputSettings")]
	public static UIManagerInputSettings Get() { }

	public float get_backButtonCooldown() { }

	public string get_backButtonVirtualButtonName() { }

	public int get_defaultPlayerIndex() { }

	public bool get_multiplayerMode() { }

	public bool get_submitTriggersPointerClick() { }

	public void set_backButtonCooldown(float value) { }

	public void set_backButtonVirtualButtonName(string value) { }

	public void set_multiplayerMode(bool value) { }

	public void set_submitTriggersPointerClick(bool value) { }

}

