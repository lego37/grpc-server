namespace SpriteShadersUltimate.Demo;

public class Demo_GUI : MonoBehaviour
{
	public static Demo_GUI instance; //Field offset: 0x0
	private GameObject displayTitlePrefab; //Field offset: 0x20
	private RectTransform propertyRect; //Field offset: 0x28
	private CanvasGroup hudCG; //Field offset: 0x30
	private Slider slider; //Field offset: 0x38
	private float scrollArea; //Field offset: 0x40
	private float targetHeight; //Field offset: 0x44

	public Demo_GUI() { }

	public void AlternativeButton() { }

	private void Awake() { }

	public void BackButton() { }

	public void CreateTitle(string title, Transform target) { }

	public static bool IsKeyword(string propName) { }

	public void ResetMaterialButton() { }

	private void Update() { }

	public void UpdateHud() { }

	public void UpdateScroll() { }

}

