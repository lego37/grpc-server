namespace Uncapped;

public class ShadowQualityController : MonoBehaviour, IInitializeHandler
{
	[SerializeField]
	private HDAdditionalLightData _light; //Field offset: 0x20
	[SerializeField]
	private List<ShadowQualityLevel> _qualityLevels; //Field offset: 0x28

	public ShadowQualityController() { }

	protected void OnDestroy() { }

	private void ShadowQualityChanged(Variable shadowQualityVariable) { }

	private override void Uncapped.Lifecycle.IInitializeHandler.Initialize() { }

}

