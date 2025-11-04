namespace Uncapped.UI;

[RequireComponent(typeof(CanvasGroup))]
public class UIFadeEffect : MonoBehaviour
{
	[SerializeField]
	private float _uiFadeSpeed; //Field offset: 0x20
	private CanvasGroup _canvasGroup; //Field offset: 0x28
	private bool _uiVisibility; //Field offset: 0x30

	[Tooltip("For editor preview debugging only. This value will not be saved.")]
	public bool UIVisibility
	{
		 get { } //Length: 5
		 set { } //Length: 266
	}

	public UIFadeEffect() { }

	public bool get_UIVisibility() { }

	public void set_UIVisibility(bool value) { }

	protected void Update() { }

	private void UpdateUIVisibility() { }

}

