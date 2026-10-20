namespace Uncapped;

public class SceneResultProvider : MonoBehaviour
{
	[SerializeField]
	private CustomPassVolume _cpVolume; //Field offset: 0x20
	[SerializeField]
	private int _copyIndex; //Field offset: 0x28

	public SceneCameraCopy CopyPass
	{
		 get { } //Length: 209
	}

	public SceneResultProvider() { }

	public SceneCameraCopy get_CopyPass() { }

}

