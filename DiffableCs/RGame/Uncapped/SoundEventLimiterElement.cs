namespace Uncapped;

public class SoundEventLimiterElement : IntegerElement<SoundEventLimiterElement, SoundEventLimiterTable>
{
	public string Name; //Field offset: 0x18
	public SoundEventType[] LimiterSoundEventType; //Field offset: 0x20
	[SerializeField]
	private uint _limiterSoundEventTypeHash; //Field offset: 0x28
	public float PercentActiveSoundEventType; //Field offset: 0x2C
	public int NumberActiveSoundEventType; //Field offset: 0x30

	public uint LimiterSoundEventTypeHash
	{
		 get { } //Length: 4
	}

	public SoundEventLimiterElement() { }

	public uint get_LimiterSoundEventTypeHash() { }

	public virtual string GetName() { }

}

