namespace Uncapped;

public class ParentEventReference
{
	[SerializeField]
	private EventClipIndex _eventClipIndex; //Field offset: 0x10

	public uint AnimationClipIndex
	{
		 get { } //Length: 4
	}

	public uint EventIndex
	{
		 get { } //Length: 112
	}

	public ParentEventReference() { }

	public uint get_AnimationClipIndex() { }

	public uint get_EventIndex() { }

}

