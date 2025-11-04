namespace Tayx.Graphy.Utils;

public class G_Singleton : MonoBehaviour
{
	private static T _instance; //Field offset: 0x0

	public static T Instance
	{
		 get { } //Length: 80
	}

	public G_Singleton`1() { }

	private void Awake() { }

	public static T get_Instance() { }

	private void OnDestroy() { }

}

