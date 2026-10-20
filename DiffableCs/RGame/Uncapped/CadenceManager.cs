namespace Uncapped;

public class CadenceManager
{
	private class RuntimeData
	{
		public CadenceRules Rule; //Field offset: 0x10
		public Queue<Single> LastExecutedGameTimes; //Field offset: 0x18

		public RuntimeData() { }

	}

	private int _keyGen; //Field offset: 0x10
	private Dictionary<CadenceHandle, RuntimeData> _runTimeDataMap; //Field offset: 0x18
	private Simulation _simulation; //Field offset: 0x20
	private GameServerIntegration _gameServer; //Field offset: 0x28

	public CadenceManager() { }

	public void DeRegister(CadenceHandle cleanUpHandle) { }

	public void Init(Simulation simulation) { }

	public bool IsReady(CadenceHandle key) { }

	public CadenceHandle Register(CadenceRules rule) { }

	public bool RequestExecution(CadenceHandle key) { }

}

