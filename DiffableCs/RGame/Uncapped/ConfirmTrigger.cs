namespace Uncapped;

[RequireComponent(typeof(MeshRenderer))]
public class ConfirmTrigger : MonoBehaviour
{
	public float Duration; //Field offset: 0x20
	private Material _material; //Field offset: 0x28
	private float _progress; //Field offset: 0x30

	public bool Completed
	{
		 get { } //Length: 16
	}

	public ConfirmTrigger() { }

	protected void Awake() { }

	public bool get_Completed() { }

	protected void OnDestroy() { }

	protected void OnEnable() { }

	[ExecuteInEditMode]
	protected void OnValidate() { }

	public void SetConfirmationColor(ConfirmationColor confirmationColor) { }

	protected void Update() { }

}

