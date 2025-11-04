namespace Uncapped;

public class UIPrefabType : IntegerElement<UIPrefabType, UIPrefabTable>
{
	internal struct PoolInformation
	{
		public bool IsModal; //Field offset: 0x0
		[Tooltip("The default capacity the pool will be created with.")]
		public int DefaultCapacity; //Field offset: 0x4
		[Tooltip("The maximum size of the pool. When the pool reaches the max size then any further instances returned to the pool will be ignored and can be garbage collected. This can be used to prevent the pool growing to a very large size.")]
		public int MaxSize; //Field offset: 0x8
		[HideInInspector]
		[Tooltip("Number of prefabs instantiated and sent to pool when created")]
		public int PrewarmAmount; //Field offset: 0xC

		private bool NotModal
		{
			private get { } //Length: 7
		}

		public PoolInformation(bool isModal = true, int defaultCapacity = 1, int maxSize = 1, int prewarmAmount = 0) { }

		private bool get_NotModal() { }

	}

	public AssetReferenceGameObject UIPrefabAsset; //Field offset: 0x18
	public SerializableType UIObjectType; //Field offset: 0x20
	public bool TakeByType; //Field offset: 0x28
	[Tooltip("If set to true, this VM (and its children) will have their lifecycle managed in a way that closely approximates how it is managed at runtime and allows mock models to be assigned in editor if one exists.\n\nIf false, bindings will still dynamically update as they did before using bespoke editor code but lifecycle functions will not be invoked")]
	public bool ManageLifecycleInEditor; //Field offset: 0x29
	public PoolInformation PoolInfo; //Field offset: 0x2C
	[Tooltip("Toggle this one for prefabs that should only be usable in a debug context when UC_CHEATS is on")]
	public bool DebugOnly; //Field offset: 0x3C

	public UIPrefabType() { }

	public virtual string GetName() { }

}

