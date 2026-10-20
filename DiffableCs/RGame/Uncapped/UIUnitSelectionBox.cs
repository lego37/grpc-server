namespace Uncapped;

public class UIUnitSelectionBox : MonoBehaviour, IInjectGameDependencies
{
	[SerializeField]
	private RectTransform _selectionBox; //Field offset: 0x20
	private Camera _camera; //Field offset: 0x28

	private Vector2 ViewportOffset
	{
		private get { } //Length: 228
	}

	public UIUnitSelectionBox() { }

	private Vector2 get_ViewportOffset() { }

	public Rect GetRect() { }

	private override void Uncapped.IInjectGameDependencies.Inject(IGameDependenciesProvider dependencies) { }

	public void UpdateSelectionBox(Vector2 startingPosition, Vector2 currentMousePosition) { }

}

