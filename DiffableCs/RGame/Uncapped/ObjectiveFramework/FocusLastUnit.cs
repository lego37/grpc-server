namespace Uncapped.ObjectiveFramework;

public class FocusLastUnit : IExectuableMeta, IObjectiveMeta
{
	[Tooltip("The type of unit to focus on (this will be the last unit produced of the specified type)")]
	public IntKey<UnitType> UnitType; //Field offset: 0x10
	[Tooltip("Enable this to have the camera smoothly pan to the focused unit. Turn this off for the camera to 'snap' to its position without panning.")]
	public bool SmoothPan; //Field offset: 0x14

	public FocusLastUnit() { }

	public override void Execute(IObjectiveContextProvider objectiveContext, IEventOwner owner, IGameDependenciesProvider deps) { }

}

