namespace Doozy.Runtime.Signals;

public class StreamId : CategoryNameId
{
	internal enum Concede
	{
		Confirm = 0,
	}

	internal enum Input
	{
		Cancel = 0,
		Click = 1,
		ClickRelease = 2,
		RightClick = 3,
		RightClickRelease = 4,
	}

	internal enum PlayerInput
	{
		Concede = 0,
		ShowOptions = 1,
		ShowOptionsMenu = 2,
	}

	internal enum Simulation
	{
		GameCompleted = 0,
		GameCreated = 1,
		GameEnded = 2,
	}

	internal enum UI
	{
		Cleanup = 0,
		Finish = 1,
		LoadoutScreen = 2,
		LoginStart = 3,
		LoginSuccess = 4,
		MainScreen = 5,
		SceneTransitionDone = 6,
		Skip = 7,
		SkipLogin = 8,
		WorldMoveLeft = 9,
		WorldMoveMain = 10,
		WorldMoveRight = 11,
	}


	public StreamId() { }

	public StreamId(string category, string name, bool custom = false) { }

	public void SetStream(SignalStream stream) { }

}

