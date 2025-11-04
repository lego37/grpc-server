namespace Uncapped;

public struct SharedMaterialInstance
{
	[CompilerGenerated]
	private readonly Material <SharedMaterial>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly Material <MaterialInstance>k__BackingField; //Field offset: 0x8

	public Material MaterialInstance
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
	}

	public Material SharedMaterial
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
	}

	public SharedMaterialInstance(Material sharedMaterial, Material materialInstance) { }

	[CompilerGenerated]
	[IsReadOnly]
	public Material get_MaterialInstance() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Material get_SharedMaterial() { }

}

