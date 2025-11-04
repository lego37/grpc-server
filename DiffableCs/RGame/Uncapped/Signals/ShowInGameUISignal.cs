namespace Uncapped.Signals;

public struct ShowInGameUISignal
{
	public bool PlayGameIntroAnimation; //Field offset: 0x0
	public bool WaitForTutorialLoading; //Field offset: 0x1

	public ShowInGameUISignal(bool playGameIntroAnimation, bool waitForTutorialLoading = false) { }

}

