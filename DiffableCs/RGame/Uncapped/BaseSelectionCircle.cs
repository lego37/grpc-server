namespace Uncapped;

public abstract class BaseSelectionCircle : MonoBehaviour
{
	private static readonly int FadeFactorId; //Field offset: 0x0
	[SerializeField]
	[Tooltip("Optional: assign if selection circle has a decal projector")]
	private DecalProjector[] _decalProjector; //Field offset: 0x20
	[SerializeField]
	[Tooltip("Optional: assign if selection circle has a renderer")]
	private Renderer _renderer; //Field offset: 0x28
	protected float _radius; //Field offset: 0x30
	protected Material _defaultSharedMaterial; //Field offset: 0x38
	protected Vector3 _defaultRendererScale; //Field offset: 0x40
	private PoolObject<Material> _rendererMaterialInstance; //Field offset: 0x50
	private Nullable<ConfirmationColor> _confirmationColor; //Field offset: 0x60
	protected SelectionVisualConfig _visualConfig; //Field offset: 0x68
	private IMaterialInstancePool _materialInstancePool; //Field offset: 0x70

	public float ConfirmationPlayDuration
	{
		 get { } //Length: 28
	}

	protected override Vector3 ProjectorSize
	{
		 get { } //Length: 29
	}

	private static BaseSelectionCircle() { }

	protected BaseSelectionCircle() { }

	public void Create(SelectionVisualConfig visualConfig, IMaterialInstancePool materialInstancePool) { }

	public float get_ConfirmationPlayDuration() { }

	protected override Vector3 get_ProjectorSize() { }

	public void Initialize(float radius) { }

	public void SetFade(float fade) { }

	private void UpdateRendererConfirmationColor(ConfirmationColor confirmationColor) { }

	public void UpdateSelectionCircleColor(ConfirmationColor color) { }

}

