namespace Uncapped;

public class GroundDecalController : MonoBehaviour
{
	[SerializeField]
	[Tooltip("Decal Being Controlled")]
	private DecalProjector _decalProjector; //Field offset: 0x20
	[SerializeField]
	[Tooltip("Fade time to transparent")]
	private float _lifetime; //Field offset: 0x28

	public GroundDecalController() { }

	[CompilerGenerated]
	private void <Awake>b__2_0(float v) { }

	protected override void Awake() { }

}

