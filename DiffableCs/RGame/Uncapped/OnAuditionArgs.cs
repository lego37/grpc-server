namespace Uncapped;

public class OnAuditionArgs : EventArgs
{
	public SoundClip SoundClip; //Field offset: 0x10

	public OnAuditionArgs(SoundClip soundClip) { }

}

