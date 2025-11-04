namespace Uncapped.UI;

public class UIMenuTutorialText : ViewModel
{
	private LocalizedString _tutorialString; //Field offset: 0x50
	private bool _enableTextBox; //Field offset: 0x58

	public private bool EnableTextBox
	{
		 get { } //Length: 5
		private set { } //Length: 146
	}

	public private LocalizedString TutorialString
	{
		 get { } //Length: 5
		private set { } //Length: 125
	}

	public UIMenuTutorialText() { }

	public bool get_EnableTextBox() { }

	public LocalizedString get_TutorialString() { }

	private void set_EnableTextBox(bool value) { }

	private void set_TutorialString(LocalizedString value) { }

	public void SetTutorialString(LocalizedString lstring) { }

}

