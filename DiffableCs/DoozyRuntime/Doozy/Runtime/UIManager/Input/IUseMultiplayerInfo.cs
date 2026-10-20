namespace Doozy.Runtime.UIManager.Input;

public interface IUseMultiplayerInfo
{

	public bool hasMultiplayerInfo
	{
		 get { } //Length: 0
	}

	public MultiplayerInfo multiplayerInfo
	{
		 get { } //Length: 0
	}

	public bool get_hasMultiplayerInfo() { }

	public MultiplayerInfo get_multiplayerInfo() { }

	public void SetMultiplayerInfo(MultiplayerInfo reference) { }

}

