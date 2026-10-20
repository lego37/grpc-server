namespace Uncapped;

public class QualityControlManager : MonoBehaviour, IInitializeHandler
{
	public List<QualityGroup> QualityGroups; //Field offset: 0x20

	public string CurrentQualityName
	{
		 get { } //Length: 425
	}

	public QualityControlManager() { }

	public string get_CurrentQualityName() { }

	public override void Initialize() { }

	protected void OnDestroy() { }

	private void OnQualityChanged(Variable _) { }

	public void Refresh() { }

}

