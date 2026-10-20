namespace Uncapped;

public class MeshLodComponent : MonoBehaviour
{
	[SerializeField]
	private MeshQualityTier[] _tiers; //Field offset: 0x20

	public MeshQualityTier[] Tiers
	{
		 get { } //Length: 5
	}

	public MeshLodComponent() { }

	private void EnableLod(int lodQuality, bool enable) { }

	public void EnableQuality(int targetQuality) { }

	public MeshQualityTier[] get_Tiers() { }

}

