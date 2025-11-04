namespace Uncapped.ObjectiveFramework;

public interface IObjectiveContextProvider
{

	public LocStringArgsContextValue LocStringArgsContext
	{
		 get { } //Length: 0
	}

	public UIFloatingKeyboardContextValue UIFloatingKeyboardContext
	{
		 get { } //Length: 0
	}

	public UIFocusContextValues UIFocusContext
	{
		 get { } //Length: 0
	}

	public WorldFocusContextValue WorldFocusContext
	{
		 get { } //Length: 0
	}

	public LocStringArgsContextValue get_LocStringArgsContext() { }

	public UIFloatingKeyboardContextValue get_UIFloatingKeyboardContext() { }

	public UIFocusContextValues get_UIFocusContext() { }

	public WorldFocusContextValue get_WorldFocusContext() { }

}

