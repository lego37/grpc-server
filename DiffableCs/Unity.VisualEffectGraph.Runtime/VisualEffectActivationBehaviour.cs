//Type is in global namespace

internal class VisualEffectActivationBehaviour : PlayableBehaviour
{
	internal enum AttributeType
	{
		Float = 1,
		Float2 = 2,
		Float3 = 3,
		Float4 = 4,
		Int32 = 5,
		Uint32 = 6,
		Boolean = 17,
	}

	internal struct EventState
	{
		public ExposedProperty attribute; //Field offset: 0x0
		public AttributeType type; //Field offset: 0x8
		public Single[] values; //Field offset: 0x10

	}

	[SerializeField]
	public ExposedProperty onClipEnter; //Field offset: 0x10
	[SerializeField]
	public ExposedProperty onClipExit; //Field offset: 0x18
	[SerializeField]
	public EventState[] clipEnterEventAttributes; //Field offset: 0x20
	[SerializeField]
	public EventState[] clipExitEventAttributes; //Field offset: 0x28

	public VisualEffectActivationBehaviour() { }

}

