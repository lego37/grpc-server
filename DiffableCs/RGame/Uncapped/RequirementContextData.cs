namespace Uncapped;

public class RequirementContextData : IContextData
{
	public IEventRequirementMonitor EventRequirement; //Field offset: 0x10

	public RequirementContextData() { }

	public static RequirementContextData Create(IEventRequirementMonitor requirementelement) { }

	private override void Uncapped.IContextData.Release() { }

}

