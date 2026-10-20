namespace Uncapped.ObjectiveFramework;

public class FocusOnLocation : IExectuableMeta, IObjectiveMeta
{
	[Tooltip("The Map Marker to focus on")]
	public MapMarkerDef MapMarker; //Field offset: 0x10
	[Tooltip("Enable this to have the camera smoothly pan to the location. Turn this off for the camera to 'snap' to its position without panning.")]
	public bool SmoothPan; //Field offset: 0x18

	public FocusOnLocation() { }

	public override void Execute(IObjectiveContextProvider objectiveContext, IEventOwner owner, IGameDependenciesProvider deps) { }

}

