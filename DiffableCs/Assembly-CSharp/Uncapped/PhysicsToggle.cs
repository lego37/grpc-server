namespace Uncapped;

public class PhysicsToggle : MonoBehaviour
{
	public Button RagdollButton; //Field offset: 0x20
	public Button ResetButton; //Field offset: 0x28
	public TMP_Text RagdollButtonText; //Field offset: 0x30
	public GameObject Prefab; //Field offset: 0x38
	private GameObject _instance; //Field offset: 0x40
	private Rigidbody[] _ragdollRigidBodies; //Field offset: 0x48
	private bool _ragdollToggleOn; //Field offset: 0x50
	private Animator _animator; //Field offset: 0x58

	public PhysicsToggle() { }

	private void Awake() { }

	private void DisableRagdoll() { }

	private void EnableRagdoll() { }

	private void ExecuteRagdollAction() { }

	private void OnRagdollButtonClicked() { }

	private void OnResetButtonClicked() { }

	private void RecreatePrefabInstance() { }

}

