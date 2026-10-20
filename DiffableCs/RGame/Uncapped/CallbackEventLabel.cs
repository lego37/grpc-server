namespace Uncapped;

public struct CallbackEventLabel
{
	public string EventName; //Field offset: 0x0
	public float Timing; //Field offset: 0x8
	public IntKey<PresentationLabel> PresentationLabel; //Field offset: 0xC
	[HideInInspector]
	public PersistentArgument ArgumentRef; //Field offset: 0x10
	[HideInInspector]
	public Serializable SerializedData; //Field offset: 0x18
	[HideInInspector]
	public int EventIndex; //Field offset: 0x20

	private void OnLabelChange() { }

}

