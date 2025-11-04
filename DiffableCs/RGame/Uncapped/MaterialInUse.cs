namespace Uncapped;

internal struct MaterialInUse
{
	[CompilerGenerated]
	private readonly int <InUseCount>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly PoolObject<Material> <MaterialInstance>k__BackingField; //Field offset: 0x8

	public int InUseCount
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 3
	}

	public PoolObject<Material> MaterialInstance
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 11
	}

	public MaterialInUse(int inUseCount, PoolObject<Material> materialInstance) { }

	[CompilerGenerated]
	[IsReadOnly]
	public int get_InUseCount() { }

	[CompilerGenerated]
	[IsReadOnly]
	public PoolObject<Material> get_MaterialInstance() { }

}

