namespace Uncapped;

[RequireComponent(typeof(UnitSelector))]
public class ConfirmationWidgetPool : MonoBehaviour
{
	[FormerlySerializedAs("poolSize")]
	[SerializeField]
	private int _poolSize; //Field offset: 0x20
	[FormerlySerializedAs("confirmTriggerPrefab")]
	[SerializeField]
	private ConfirmTrigger _confirmTriggerPrefab; //Field offset: 0x28
	private int _nextIndex; //Field offset: 0x30
	private PoolObject<GameObject>[] _widgetPool; //Field offset: 0x38
	private IGameObjectPool _gameObjectPool; //Field offset: 0x40

	public ConfirmationWidgetPool() { }

	protected void Awake() { }

	public void Init(IGameObjectPool gameObjectPool) { }

	public void PlaceConfirmationWidget(Vector3 worldPosition, ConfirmationColor confirmationColor) { }

}

