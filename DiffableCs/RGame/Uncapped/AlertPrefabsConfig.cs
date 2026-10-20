namespace Uncapped;

[CreateAssetMenu(fileName = "AlertPrefabsConfig", menuName = "Scriptable Objects/Alerts/Alert Prefabs Config", order = 1)]
public class AlertPrefabsConfig : ScriptableObject
{
	[SerializeField]
	private AlertPrefab[] _alertPrefabs; //Field offset: 0x18

	public AlertPrefab[] AlertPrefabs
	{
		 get { } //Length: 5
	}

	public AlertPrefabsConfig() { }

	public AlertPrefab[] get_AlertPrefabs() { }

	protected void OnValidate() { }

}

