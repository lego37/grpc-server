namespace Doozy.Runtime.UIManager;

public class UIViewId : CategoryNameId
{
	internal enum Game
	{
		Options = 0,
		ShowOptions = 1,
	}

	internal enum UI
	{
		IntroVideo = 0,
		SplashSlide1 = 1,
		SplashSlide2 = 2,
	}


	public UIViewId() { }

	public UIViewId(string category, string name, bool custom = false) { }

}

