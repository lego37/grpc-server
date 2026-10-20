namespace MagicaCloth2;

[AddComponentMenu("MagicaCloth2/MagicaSettings")]
[HelpURL("https://magicasoft.jp/en/mc2_settings_component/")]
public class MagicaSettings : ClothBehaviour
{
	internal enum RefreshMode
	{
		OnAwake = 0,
		EveryFrame = 1,
	}

	public RefreshMode refreshMode; //Field offset: 0x20
	[Range(30, 150)]
	public int simulationFrequency; //Field offset: 0x24
	[Range(1, 5)]
	public int maxSimulationCountPerFrame; //Field offset: 0x28

	public MagicaSettings() { }

	public void Awake() { }

	public void Refresh() { }

	public void Update() { }

}

