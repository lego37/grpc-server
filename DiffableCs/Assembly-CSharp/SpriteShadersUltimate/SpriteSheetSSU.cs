namespace SpriteShadersUltimate;

public class SpriteSheetSSU : MonoBehaviour
{
	public bool updateChanges; //Field offset: 0x20
	private SpriteRenderer spriteRenderer; //Field offset: 0x28
	private Image image; //Field offset: 0x30
	private Sprite lastSprite; //Field offset: 0x38

	public SpriteSheetSSU() { }

	private void Awake() { }

	public static Vector4 GetSheetVector(Sprite sprite) { }

	private void LateUpdate() { }

	public void UpdateSpriteRect() { }

}

