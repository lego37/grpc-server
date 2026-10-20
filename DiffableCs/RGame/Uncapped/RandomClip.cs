namespace Uncapped;

public class RandomClip
{
	[ReadOnly]
	[Tooltip("Internal name")]
	public string Name; //Field offset: 0x10
	[Tooltip("Container executed when selected")]
	public AudioContainer Container; //Field offset: 0x18
	[HideInInspector]
	public AudioContainerState State; //Field offset: 0x20
	[Range(0, 10000)]
	[Tooltip("weighting to alter random chance to play")]
	public int Weight; //Field offset: 0x28

	public RandomClip() { }

}

