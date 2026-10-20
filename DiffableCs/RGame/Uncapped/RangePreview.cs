namespace Uncapped;

[RequireComponent(typeof(DecalProjector))]
public class RangePreview : MonoBehaviour
{
	private const float ProjectionDepth = 2; //Field offset: 0x0
	private DecalProjector _decalProjector; //Field offset: 0x20
	private Material _originalMaterial; //Field offset: 0x28

	public RangePreview() { }

	protected void Awake() { }

	public void SetColor(ConfirmationColor color) { }

	public void SetSize(float radius) { }

}

