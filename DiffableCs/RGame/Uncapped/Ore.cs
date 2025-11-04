namespace Uncapped;

public class Ore : MonoBehaviour
{
	private static MaterialPropertyBlock PropertyBlock; //Field offset: 0x0
	[SerializeField]
	[Tooltip("GameObject activated when there is remaining resources to mine")]
	private GameObject _remainingResourcesContent; //Field offset: 0x20
	[SerializeField]
	[Tooltip("GameObject activated when there is no remaining resources to mine")]
	private GameObject _emptyResourcesContent; //Field offset: 0x28
	[SerializeField]
	private Renderer _resourceProgressRenderer; //Field offset: 0x30
	[SerializeField]
	private IntKey<MaterialPropertyName> _progressPropertyName; //Field offset: 0x38

	public Ore() { }

	public void SetRemainingResources(float percentRemaining) { }

}

