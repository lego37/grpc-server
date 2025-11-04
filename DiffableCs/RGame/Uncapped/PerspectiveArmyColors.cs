namespace Uncapped;

[CreateAssetMenu(fileName = "PerspectiveArmyColors", menuName = "Scriptable Objects/PerspectiveArmyColors")]
public class PerspectiveArmyColors : ScriptableObject
{
	public ArmyMinimapColors MinimapColors; //Field offset: 0x18
	public Color HealthbarColor; //Field offset: 0x20
	public Color PlayerNameColor; //Field offset: 0x30

	public PerspectiveArmyColors() { }

}

