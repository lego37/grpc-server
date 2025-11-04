namespace SpriteShadersUltimate.Demo;

public class Demo_Player : MonoBehaviour
{
	public static Demo_Player instance; //Field offset: 0x0
	[Header("Sprites:")]
	public List<Sprite> idleSprites; //Field offset: 0x20
	public List<Sprite> runningSprites; //Field offset: 0x28
	public List<Sprite> hurtSprites; //Field offset: 0x30
	[Header("Other:")]
	public bool ignoreMaterials; //Field offset: 0x38
	private SpriteRenderer spriteRenderer; //Field offset: 0x40
	private Rigidbody2D rig; //Field offset: 0x48
	private float nextFrame; //Field offset: 0x50
	private int currentIndex; //Field offset: 0x54
	private List<Sprite> currentAnimation; //Field offset: 0x58
	private Material originalMaterial; //Field offset: 0x60
	private Material currentMaterial; //Field offset: 0x68
	private Vector3 snapPosition; //Field offset: 0x70
	private bool isShadow; //Field offset: 0x7C

	public Demo_Player() { }

	public void ApplyMaterial(Material material) { }

	public void GetHurt(Vector2 velocity) { }

	private void PlayAnimation(List<Sprite> animation) { }

	public void ResetMaterial() { }

	public void ResetPosition() { }

	public void SnapPosition(Vector3 newPosition) { }

	private void Start() { }

	private void Update() { }

}

