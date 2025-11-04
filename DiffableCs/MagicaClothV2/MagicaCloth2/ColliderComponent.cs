namespace MagicaCloth2;

public abstract class ColliderComponent : ClothBehaviour, IDataValidate
{
	public Vector3 center; //Field offset: 0x20
	[SerializeField]
	protected Vector3 size; //Field offset: 0x2C
	private HashSet<Int32> teamIdSet; //Field offset: 0x38

	protected ColliderComponent() { }

	public abstract void DataValidate() { }

	internal void Exit(int teamId) { }

	public abstract ColliderType GetColliderType() { }

	public float GetScale() { }

	public override Vector3 GetSize() { }

	protected override void OnDestroy() { }

	protected override void OnDisable() { }

	protected override void OnEnable() { }

	protected override void OnValidate() { }

	internal void Register(int teamId) { }

	public void SetSize(Vector3 size) { }

	protected override void Start() { }

	public void UpdateParameters() { }

}

