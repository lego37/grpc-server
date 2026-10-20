namespace Flexalon;

[ExecuteAlways]
[RequireComponent(typeof(FlexalonResult))]
public abstract class FlexalonComponent : MonoBehaviour
{
	private static readonly int _currentVersion; //Field offset: 0x0
	protected FlexalonNode _node; //Field offset: 0x20
	[FormerlySerializedAs("_initialized")]
	[HideInInspector]
	[SerializeField]
	private int _version; //Field offset: 0x28

	public FlexalonNode Node
	{
		 get { } //Length: 5
	}

	private static FlexalonComponent() { }

	protected FlexalonComponent() { }

	protected override void DoOnDisable() { }

	protected override void DoOnEnable() { }

	public override void DoUpdate() { }

	public void ForceUpdate() { }

	public FlexalonNode get_Node() { }

	protected override void Initialize() { }

	public void MarkDirty() { }

	private void OnDestroy() { }

	private void OnDidApplyAnimationProperties() { }

	private void OnDisable() { }

	private void OnEnable() { }

	protected override void ResetProperties() { }

	private void Update() { }

	protected override void UpdateProperties() { }

	protected override void Upgrade(int fromVersion) { }

}

