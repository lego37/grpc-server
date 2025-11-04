namespace Uncapped;

public class TailoredUXConfiguration
{
	[SerializeField]
	[Tooltip("The number of times to flash the proving grounds play button")]
	private uint _flashPlayButtonCount; //Field offset: 0x10

	public uint FlashPlayButtonCount
	{
		 get { } //Length: 112
	}

	public TailoredUXConfiguration() { }

	public uint get_FlashPlayButtonCount() { }

}

