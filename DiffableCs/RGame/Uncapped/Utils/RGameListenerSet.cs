namespace Uncapped.Utils;

public struct RGameListenerSet
{
	public Action GamePresentationStartedEvent; //Field offset: 0x0
	public EventHandler<SimulationShutdownEventArgs> SimulationShutdownEvent; //Field offset: 0x8
	public Action<UIPostGameFlowEndSignal> UIPostGameFlowEnd; //Field offset: 0x10
	public Action<DisconnectQuitGameSignal> DisconnectQuitGame; //Field offset: 0x18

}

