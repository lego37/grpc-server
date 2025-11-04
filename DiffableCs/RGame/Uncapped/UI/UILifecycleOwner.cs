namespace Uncapped.UI;

public sealed class UILifecycleOwner
{
	[CompilerGenerated]
	private bool <IsInitialized>k__BackingField; //Field offset: 0x10
	public Action ReleaseEvent; //Field offset: 0x18
	[CompilerGenerated]
	private UIObject <Root>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private IntKey<UIPrefabType> <PrefabType>k__BackingField; //Field offset: 0x28
	private UIContainer _uiContainer; //Field offset: 0x30
	private IUIObjectPool _pool; //Field offset: 0x38
	private ISerializableModelReceiver[] _serializableModelReceivers; //Field offset: 0x40
	private ICreateHandler[] _createHandlers; //Field offset: 0x48
	private IInitializeHandler[] _initializeHandlers; //Field offset: 0x50
	private IReleaseHandler[] _resetHandlers; //Field offset: 0x58
	private IDestroyHandler[] _destroyHandlers; //Field offset: 0x60

	public bool ContainerDeactivatesGameObject
	{
		 get { } //Length: 236
	}

	public private bool IsInitialized
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public bool IsTransitioningIn
	{
		 get { } //Length: 236
	}

	public private IntKey<UIPrefabType> PrefabType
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private UIObject Root
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	private UILifecycleOwner(IMenuDependenciesProvider deps, IGameDependenciesProvider gameDeps, UIObject root, IntKey<UIPrefabType> prefabType) { }

	public static UILifecycleOwner Create(IMenuDependenciesProvider menuDeps, IGameDependenciesProvider gameDeps, UIObject root) { }

	public static UILifecycleOwner Create(IMenuDependenciesProvider menuDeps, IGameDependenciesProvider gameDeps, UIObject root, IntKey<UIPrefabType> prefabType) { }

	public void Destroy() { }

	public bool get_ContainerDeactivatesGameObject() { }

	[CompilerGenerated]
	public bool get_IsInitialized() { }

	public bool get_IsTransitioningIn() { }

	[CompilerGenerated]
	public IntKey<UIPrefabType> get_PrefabType() { }

	[CompilerGenerated]
	public UIObject get_Root() { }

	public void Initialize() { }

	private void OnHiddenCompleted() { }

	public void Release() { }

	[CompilerGenerated]
	private void set_IsInitialized(bool value) { }

	[CompilerGenerated]
	private void set_PrefabType(IntKey<UIPrefabType> value) { }

	[CompilerGenerated]
	private void set_Root(UIObject value) { }

	public void TransitionIn() { }

	public void TransitionOut(bool isInstant = false) { }

	public void UpdateSerializableModel(ISerializableModel model) { }

}

