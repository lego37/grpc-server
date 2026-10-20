namespace Uncapped;

public class SequenceClip
{
	[Tooltip("Internal name")]
	public string Name; //Field offset: 0x10
	[Tooltip("Container executed during sequence step")]
	public AudioContainer Container; //Field offset: 0x18
	[HideInInspector]
	public AudioContainerState State; //Field offset: 0x20
	[Tooltip("Delay before playing clip")]
	public float InitialDelay; //Field offset: 0x28

	public SequenceClip() { }

}

