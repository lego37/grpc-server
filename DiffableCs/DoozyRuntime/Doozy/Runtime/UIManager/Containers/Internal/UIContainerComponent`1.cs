namespace Doozy.Runtime.UIManager.Containers.Internal;

public abstract class UIContainerComponent : UIContainer
{
	[CompilerGenerated]
	private static readonly HashSet<T> <database>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private T <component>k__BackingField; //Field offset: 0x0

	public private T component
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	[ClearOnReload]
	public static HashSet<T> database
	{
		[CompilerGenerated]
		 get { } //Length: 153
	}

	private static UIContainerComponent`1() { }

	protected UIContainerComponent`1() { }

	protected virtual void Awake() { }

	[CompilerGenerated]
	public T get_component() { }

	[CompilerGenerated]
	public static HashSet<T> get_database() { }

	protected virtual void OnDestroy() { }

	protected virtual void OnEnable() { }

	[CompilerGenerated]
	private void set_component(T value) { }

}

