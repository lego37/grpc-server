namespace Uncapped;

public class UnitStateEvent
{
	public IntKey<EventRequirementElement> EventRequirement; //Field offset: 0x10
	public EventRequirementElement CustomRequirement; //Field offset: 0x18
	[SerializeReference]
	public IUnitEventData EventData; //Field offset: 0x20
	public bool OnceInALifeTime; //Field offset: 0x28

	public UnitStateEvent() { }

	public EventRequirementElement ResolveEventRequirement() { }

}

