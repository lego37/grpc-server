namespace Uncapped.ObjectiveFramework;

[MovedFrom(True, null, null, "TriggerAnnouncerEventOnCondition")]
public class TriggerAnnouncerEvent : IExectuableMeta, IObjectiveMeta
{
	public IntKey<AlertEventRequirementElement> FTUEEvent; //Field offset: 0x10
	public AlertType ShouldPingType; //Field offset: 0x14

	public TriggerAnnouncerEvent() { }

	public override void Execute(IObjectiveContextProvider objectiveContext, IEventOwner owner, IGameDependenciesProvider deps) { }

}

