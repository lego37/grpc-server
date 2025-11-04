namespace Uncapped;

public interface IPlayerInputSubscriber
{

	public void SubscribeInputActions(PlayerInputHandler playerInputHandler) { }

	public void UnsubscribeInputActions(PlayerInputHandler playerInputHandler) { }

}

