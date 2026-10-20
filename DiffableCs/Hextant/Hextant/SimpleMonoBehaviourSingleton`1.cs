namespace Hextant;

public class SimpleMonoBehaviourSingleton : MonoBehaviour
{
	private static T _instance; //Field offset: 0x0

	public static T instance
	{
		 get { } //Length: 80
	}

	public SimpleMonoBehaviourSingleton`1() { }

	protected override void Awake() { }

	public static T get_instance() { }

	protected override void OnDestroy() { }

}

