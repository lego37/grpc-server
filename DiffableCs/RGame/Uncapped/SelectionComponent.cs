namespace Uncapped;

public class SelectionComponent : MonoBehaviour, IInjectGameDependencies, ICreateHandler, IInitializeHandler
{
	[SerializeField]
	private Unit _unit; //Field offset: 0x20
	[SerializeField]
	[Tooltip("Prefab to draw under this unit when it is selected")]
	private SelectionCircle _selectionCirclePrefab; //Field offset: 0x28
	private SelectionCircle _selectionCircle; //Field offset: 0x30
	[SerializeField]
	[Tooltip("Prefab to draw under this unit when it is being highlighted/previewed for selection (i.e. selection hasn't been applied yet because user hasn't released the mouse button/drag box).")]
	private PreviewSelectionCircle _previewSelectionCirclePrefab; //Field offset: 0x38
	private PreviewSelectionCircle _previewSelectionCircle; //Field offset: 0x40
	[SerializeField]
	[Tooltip("Override the radius from the unit's entity config for calculating the size of the SelectionCircle and PreviewSelectionCircle")]
	private bool _shouldOverrideRadius; //Field offset: 0x48
	[SerializeField]
	private float _overrideRadius; //Field offset: 0x4C
	public SelectionState SelectionState; //Field offset: 0x50
	public TargetState TargetState; //Field offset: 0x54
	public ConfirmationColor TargetEffectColor; //Field offset: 0x58
	public bool IsFriendly; //Field offset: 0x5C
	public bool PendingTargetConfirmed; //Field offset: 0x5D
	private SelectionVisualConfig _visualConfig; //Field offset: 0x60
	private IMaterialInstancePool _materialInstancePool; //Field offset: 0x68

	public PreviewSelectionCircle PreviewSelectionCircle
	{
		 get { } //Length: 5
	}

	public SelectionCircle SelectionCircle
	{
		 get { } //Length: 5
	}

	public SelectionComponent() { }

	public PreviewSelectionCircle get_PreviewSelectionCircle() { }

	public SelectionCircle get_SelectionCircle() { }

	private override void Uncapped.IInjectGameDependencies.Inject(IGameDependenciesProvider dependencies) { }

	private override void Uncapped.Lifecycle.ICreateHandler.Create() { }

	private override void Uncapped.Lifecycle.IInitializeHandler.Initialize() { }

}

