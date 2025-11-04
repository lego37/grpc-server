namespace SpriteShadersUltimate.Demo;

public class Demo_Shaders : MonoBehaviour
{
	public static Demo_Shaders instance; //Field offset: 0x0
	public static float zoomFactor; //Field offset: 0x8
	private GameObject environmentGO; //Field offset: 0x20
	private List<SpriteRenderer> environmentSprites; //Field offset: 0x28
	private Vector3 currentPosition; //Field offset: 0x30
	private float lastZoomFactor; //Field offset: 0x3C

	public Demo_Shaders() { }

	public bool AllowMovement() { }

	private void Awake() { }

	public bool FadeInGUI() { }

	private void Update() { }

}

