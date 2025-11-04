namespace Uncapped;

public class AlertPrefab
{
	[SerializeField]
	private AlertType _alertType; //Field offset: 0x10
	[SerializeField]
	private GameObject _prefab; //Field offset: 0x18

	public AlertType AlertType
	{
		 get { } //Length: 112
	}

	public GameObject Prefab
	{
		 get { } //Length: 5
	}

	public AlertPrefab() { }

	public AlertType get_AlertType() { }

	public GameObject get_Prefab() { }

}

