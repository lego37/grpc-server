namespace Uncapped.UI;

public class UIGameScreenInput : MonoBehaviour, IInjectGameDependencies, ICreateHandler, IUIPointerChecker
{
	[SerializeField]
	private GameObject _screen; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private UIUnitSelectionBox <UnitSelectionBox>k__BackingField; //Field offset: 0x28
	private PointerEventData _pointerEventData; //Field offset: 0x30
	private List<RaycastResult> _raycastResultsTemp; //Field offset: 0x38
	private CameraController _cameraController; //Field offset: 0x40

	public private UIUnitSelectionBox UnitSelectionBox
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public UIGameScreenInput() { }

	[CompilerGenerated]
	public UIUnitSelectionBox get_UnitSelectionBox() { }

	public override bool IsPointerOutsideCameraViewport(Vector2 position) { }

	public override bool IsPointerOverUI(Vector2 position) { }

	public override bool IsPointerOverUIObject(Vector2 position, GameObject target) { }

	[CompilerGenerated]
	private void set_UnitSelectionBox(UIUnitSelectionBox value) { }

	private override void Uncapped.IInjectGameDependencies.Inject(IGameDependenciesProvider dependencies) { }

	private override void Uncapped.Lifecycle.ICreateHandler.Create() { }

}

