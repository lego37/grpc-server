namespace Uncapped;

public class SimTimeScheduler : IScheduler
{
	private Simulation _simulation; //Field offset: 0x10
	private ServiceManager _serverManager; //Field offset: 0x18
	private PriorityQueue<IScheduleTask, Int32> _scheduledTask; //Field offset: 0x20

	public SimTimeScheduler() { }

	public void Init(Simulation simulation, ServiceManager serverManager) { }

	public void ProcessUpdate() { }

	public void Reset() { }

	private void SimEvent_SimulationShutdown(object sender, SimulationShutdownEventArgs args) { }

	private override void Uncapped.IScheduler.Schedule(IScheduleTask task, float delay) { }

}

