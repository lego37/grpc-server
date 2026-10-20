namespace Uncapped.UI;

public class ShowUIObjectComponent : MonoBehaviour, IInjectMenuDependencies
{
	[SerializeField]
	private ShowUIObject _showUIObject; //Field offset: 0x20
	public UnityEvent ShownEvent; //Field offset: 0x28
	public UnityEvent HiddenEvent; //Field offset: 0x30
	private IUIObjectPool _pool; //Field offset: 0x38
	private UIObject _uiObject; //Field offset: 0x40

	public bool IsShown
	{
		 get { } //Length: 202
	}

	public ShowUIObjectComponent() { }

	public bool get_IsShown() { }

	public void Hide() { }

	public override void Inject(IMenuDependenciesProvider dependencies) { }

	private void OnRelease() { }

	public void Show() { }

	public void ToggleShown() { }

}

