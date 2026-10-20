namespace Uncapped;

public class SimulationSignalEvents
{
	private SignalStream _gameCreatedSignal; //Field offset: 0x10
	private SignalStream _gameCompletedSignal; //Field offset: 0x18
	private SignalStream _gameEndedSignal; //Field offset: 0x20

	public SimulationSignalEvents() { }

	public void Init(IGameDependenciesProvider deps) { }

	private void Simulation_GameCompleted(object sender, GameCompletedEventArgs e) { }

	private void Simulation_GameCreated(object sender, GameCreatedEventArgs e) { }

	private void Simulation_SimulationShutdown(object sender, SimulationShutdownEventArgs e) { }

}

