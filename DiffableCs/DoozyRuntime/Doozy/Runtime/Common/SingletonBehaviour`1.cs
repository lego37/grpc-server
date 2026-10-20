namespace Doozy.Runtime.Common;

public abstract class SingletonBehaviour : MonoBehaviour
{
	[CompilerGenerated]
	private static bool <applicationIsQuitting>k__BackingField; //Field offset: 0x0
	[ClearOnReload]
	private static T s_instance; //Field offset: 0x0

	[ClearOnReload(False)]
	protected static bool applicationIsQuitting
	{
		[CompilerGenerated]
		 get { } //Length: 80
		[CompilerGenerated]
		 set { } //Length: 85
	}

	public static T instance
	{
		 get { } //Length: 1290
	}

	protected SingletonBehaviour`1() { }

	protected override void Awake() { }

	[CompilerGenerated]
	protected static bool get_applicationIsQuitting() { }

	public static T get_instance() { }

	protected override void OnApplicationQuit() { }

	protected override void OnDestroy() { }

	[CompilerGenerated]
	protected static void set_applicationIsQuitting(bool value) { }

}

