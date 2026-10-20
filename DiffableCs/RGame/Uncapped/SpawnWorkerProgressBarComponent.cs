namespace Uncapped;

public class SpawnWorkerProgressBarComponent : MonoBehaviour
{
	[SerializeField]
	private float _progressBarYOffset; //Field offset: 0x20

	public Vector3 ProgressBarOffset
	{
		 get { } //Length: 20
	}

	public SpawnWorkerProgressBarComponent() { }

	public Vector3 get_ProgressBarOffset() { }

}

