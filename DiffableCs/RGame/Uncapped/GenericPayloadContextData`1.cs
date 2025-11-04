namespace Uncapped;

public class GenericPayloadContextData : IContextData
{
	[CompilerGenerated]
	private TPayload <Payload>k__BackingField; //Field offset: 0x0

	public private TPayload Payload
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public GenericPayloadContextData`1() { }

	public static GenericPayloadContextData<TPayload> Get(TPayload payload) { }

	[CompilerGenerated]
	public TPayload get_Payload() { }

	public override void Release() { }

	[CompilerGenerated]
	private void set_Payload(TPayload value) { }

}

