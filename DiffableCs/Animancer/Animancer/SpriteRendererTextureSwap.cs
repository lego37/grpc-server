namespace Animancer;

[AddComponentMenu("Animancer/Sprite Renderer Texture Swap")]
[DefaultExecutionOrder(30000)]
[HelpURL("https://kybernetik.com.au/animancer/api/Animancer/SpriteRendererTextureSwap")]
public class SpriteRendererTextureSwap : MonoBehaviour
{
	public const int DefaultExecutionOrder = 30000; //Field offset: 0x0
	private static readonly Dictionary<Texture2D, Dictionary`2<Sprite, Sprite>> TextureToSpriteMap; //Field offset: 0x0
	[SerializeField]
	[Tooltip("The SpriteRenderer that will have its Sprite modified")]
	private SpriteRenderer _Renderer; //Field offset: 0x20
	[SerializeField]
	[Tooltip("The replacement for the original Sprite texture")]
	private Texture2D _Texture; //Field offset: 0x28
	private Dictionary<Sprite, Sprite> _SpriteMap; //Field offset: 0x30

	public SpriteRenderer Renderer
	{
		 get { } //Length: 5
	}

	public Texture2D Texture
	{
		 get { } //Length: 5
		 set { } //Length: 91
	}

	private static SpriteRendererTextureSwap() { }

	public SpriteRendererTextureSwap() { }

	protected override void Awake() { }

	public void ClearCache() { }

	public static void DestroySprites(Dictionary<Sprite, Sprite> spriteMap) { }

	public static void DestroySprites(Texture2D texture) { }

	public SpriteRenderer get_Renderer() { }

	public Texture2D get_Texture() { }

	public static Dictionary<Sprite, Sprite> GetSpriteMap(Texture2D texture) { }

	protected override void LateUpdate() { }

	protected override void OnValidate() { }

	private void RefreshSpriteMap() { }

	public void set_Texture(Texture2D value) { }

	public static bool TrySwapTexture(Dictionary<Sprite, Sprite> spriteMap, Texture2D texture, ref Sprite sprite) { }

}

