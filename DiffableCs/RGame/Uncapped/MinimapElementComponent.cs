namespace Uncapped;

public class MinimapElementComponent : MonoBehaviour
{
	public RectTransform Transform; //Field offset: 0x20
	public Image Image; //Field offset: 0x28
	public int SpriteIndex; //Field offset: 0x30
	public uint ZPriority; //Field offset: 0x34
	public bool UseOnHitAnimation; //Field offset: 0x38
	public bool UseEnemyOnDeathColor; //Field offset: 0x39

	public MinimapElementComponent() { }

}

