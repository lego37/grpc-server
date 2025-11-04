namespace Uncapped;

public class MenuUIState
{
	public UI ScreenName; //Field offset: 0x10
	public IntKey<MenuUIStateLabel> StateLabelIntKey; //Field offset: 0x14
	public bool CanTrigger; //Field offset: 0x18
	public DateTime LastTriggeredUTCTime; //Field offset: 0x20
	[CompilerGenerated]
	private SignalStream <ScreenSignalStream>k__BackingField; //Field offset: 0x28

	public private SignalStream ScreenSignalStream
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public MenuUIState(UI screenName, IntKey<MenuUIStateLabel> stateLabelIntKey, bool canTrigger = true) { }

	[CompilerGenerated]
	public SignalStream get_ScreenSignalStream() { }

	[CompilerGenerated]
	private void set_ScreenSignalStream(SignalStream value) { }

}

