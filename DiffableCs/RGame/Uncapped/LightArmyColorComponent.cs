namespace Uncapped;

[RequireComponent(typeof(Light))]
public class LightArmyColorComponent : MonoBehaviour, IArmyColorsHandler
{
	private Light _light; //Field offset: 0x20
	private Color _prefabColor; //Field offset: 0x28
	public string ShaderColorPropertyName; //Field offset: 0x38

	public LightArmyColorComponent() { }

	private override void Uncapped.IArmyColorsHandler.SetCosmeticArmyColors(IntKey<CosmeticItem> armyColorsKey) { }

}

