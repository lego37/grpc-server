namespace Uncapped;

[DisplayName("Multiple")]
public class ClipSelectionRandom : ClipSelection
{
	public RandomStyle DefaultRandomStyle; //Field offset: 0x10
	[Tooltip("If true, a new animation clip will be selected when the previous clip ends. If false, the same animation will loop continually until a state change occurs")]
	public bool EverChanging; //Field offset: 0x14
	public int DontRepeatLastNClips; //Field offset: 0x18
	public ClipConfigRandom[] Clips; //Field offset: 0x20

	private bool CanUseDontRepeatLastNClips
	{
		private get { } //Length: 57
	}

	public virtual IEnumerable<IClipConfig> ClipConfigs
	{
		 get { } //Length: 5
	}

	private string DontRepeatMessage
	{
		private get { } //Length: 232
	}

	public virtual bool HasRandom
	{
		 get { } //Length: 3
	}

	public ClipSelectionRandom() { }

	private bool get_CanUseDontRepeatLastNClips() { }

	public virtual IEnumerable<IClipConfig> get_ClipConfigs() { }

	private string get_DontRepeatMessage() { }

	public virtual bool get_HasRandom() { }

	public virtual string ToString() { }

}

