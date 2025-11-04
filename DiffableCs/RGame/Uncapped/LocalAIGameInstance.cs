namespace Uncapped;

[Inspectable]
public class LocalAIGameInstance : IGameInstance, IDisposable
{
	private ServiceManager _serverManager; //Field offset: 0x10
	private Simulation _playerSimReference; //Field offset: 0x18
	private int _currentFrameBufferIndex; //Field offset: 0x20
	private SimFrameComponentBuffers _simFrameBuffers; //Field offset: 0x28
	private UnitLabelCache _unitLabelCache; //Field offset: 0x30

	public override IReadOnlySimFrameComponentBuffers SimFrame
	{
		 get { } //Length: 5
	}

	private override bool Uncapped.IGameInstance.IsOwnerOfSimulation
	{
		private get { } //Length: 3
	}

	private override ServiceManager Uncapped.IGameInstance.ServerManager
	{
		private get { } //Length: 5
	}

	private override Simulation Uncapped.IGameInstance.Simulation
	{
		private get { } //Length: 5
	}

	private override UnitManager Uncapped.IGameInstance.UnitManager
	{
		private get { } //Length: 62
	}

	public LocalAIGameInstance(Simulation sim, IStaticGameDataProvider staticGameDataProvider, GlobalConfigDefinition globalConfig, ClientGlobalConfigDefinition clientGlobalConfig, IDeckSelector deckSelector, Cosmetics cosmetics, uint connectSeqId) { }

	public override void Dispose() { }

	public override IReadOnlySimFrameComponentBuffers get_SimFrame() { }

	private override bool Uncapped.IGameInstance.get_IsOwnerOfSimulation() { }

	private override ServiceManager Uncapped.IGameInstance.get_ServerManager() { }

	private override Simulation Uncapped.IGameInstance.get_Simulation() { }

	private override UnitManager Uncapped.IGameInstance.get_UnitManager() { }

	private override void Uncapped.IGameInstance.HandleApplicationQuit() { }

	private override void Uncapped.IGameInstance.ProcessLateUpdate() { }

	private override void Uncapped.IGameInstance.ProcessUpdate() { }

}

