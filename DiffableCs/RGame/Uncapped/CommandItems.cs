namespace Uncapped;

public class CommandItems : IPlayerInputSubscriber
{
	private static CommandItems InstanceInternal; //Field offset: 0x0
	private Simulation _simulation; //Field offset: 0x10
	private SignalRouter _signalRouter; //Field offset: 0x18

	public static CommandItems Instance
	{
		 get { } //Length: 183
	}

	public CommandItems() { }

	public static CommandItems get_Instance() { }

	public void RegisterAllCommands(IGameDependenciesProvider gameDependencies, IMenuDependenciesProvider menuDependencies) { }

	private override void Uncapped.IPlayerInputSubscriber.SubscribeInputActions(PlayerInputHandler playerInputHandler) { }

	private override void Uncapped.IPlayerInputSubscriber.UnsubscribeInputActions(PlayerInputHandler playerInputHandler) { }

}

