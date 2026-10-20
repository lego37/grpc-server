namespace Uncapped;

public interface IGameInstance : IDisposable
{

	public bool IsOwnerOfSimulation
	{
		 get { } //Length: 0
	}

	public ServiceManager ServerManager
	{
		 get { } //Length: 0
	}

	public IReadOnlySimFrameComponentBuffers SimFrame
	{
		 get { } //Length: 0
	}

	public Simulation Simulation
	{
		 get { } //Length: 0
	}

	public UnitManager UnitManager
	{
		 get { } //Length: 0
	}

	public bool get_IsOwnerOfSimulation() { }

	public ServiceManager get_ServerManager() { }

	public IReadOnlySimFrameComponentBuffers get_SimFrame() { }

	public Simulation get_Simulation() { }

	public UnitManager get_UnitManager() { }

	public void HandleApplicationQuit() { }

	public void ProcessLateUpdate() { }

	public void ProcessUpdate() { }

}

