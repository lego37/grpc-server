namespace Uncapped.UI;

[RequireComponent(typeof(Graphic))]
public class UIDragRotatePreview : MonoBehaviour, IDragHandler, IEventSystemHandler, IBeginDragHandler, IInjectMenuDependencies, ICreateHandler
{
	private Graphic _graphic; //Field offset: 0x20
	private IMenuSceneManager _menuSceneManager; //Field offset: 0x28
	private Vector2 _lastDragPosition; //Field offset: 0x30
	[SerializeField]
	[Tooltip("Number of full rotations performed per pixels of entire rect transform width dragged")]
	private float _rotationsPerWidth; //Field offset: 0x38

	public UIDragRotatePreview() { }

	private override void Uncapped.Lifecycle.ICreateHandler.Create() { }

	private override void Uncapped.UI.IInjectMenuDependencies.Inject(IMenuDependenciesProvider dependencies) { }

	private override void UnityEngine.EventSystems.IBeginDragHandler.OnBeginDrag(PointerEventData eventData) { }

	private override void UnityEngine.EventSystems.IDragHandler.OnDrag(PointerEventData eventData) { }

}

