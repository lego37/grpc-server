namespace Uncapped;

[CreateAssetMenu(fileName = "CosmeticArmyColors", menuName = "Scriptable Objects/CosmeticArmyColors")]
public class CosmeticArmyColors : ScriptableObject
{
	[Tooltip("Used in for UI elements that should be tied to the cosmetic color selection")]
	public Color UIColor; //Field offset: 0x18
	[SerializeReference]
	public ShaderParam[] ShaderParams; //Field offset: 0x28

	public CosmeticArmyColors() { }

}

