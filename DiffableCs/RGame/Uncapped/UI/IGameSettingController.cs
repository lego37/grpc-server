namespace Uncapped.UI;

public interface IGameSettingController
{

	public DevFlowGameTypes DevFlowGameTypes
	{
		 get { } //Length: 0
	}

	public DevFlowGameTypes get_DevFlowGameTypes() { }

	public GameModeConfig GetConfigForMode(GameMode gameMode) { }

	public void SetDevGameModeConfig(GameModeConfig modeConfig) { }

}

