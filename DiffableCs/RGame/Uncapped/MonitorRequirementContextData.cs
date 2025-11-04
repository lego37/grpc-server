namespace Uncapped;

public class MonitorRequirementContextData : IContextData
{
	public IEventRequirementMonitor EventRequirement; //Field offset: 0x10

	public MonitorRequirementContextData() { }

	public static MonitorRequirementContextData Create(IEventRequirementMonitor requirementelement) { }

	private override void Uncapped.IContextData.Release() { }

}

