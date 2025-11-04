namespace Uncapped;

public class TutorialBotMatchScreenModel
{
	internal enum DialogueState
	{
		Start = 0,
		Retry = 1,
	}

	public DialogueState State; //Field offset: 0x10

	public TutorialBotMatchScreenModel() { }

}

