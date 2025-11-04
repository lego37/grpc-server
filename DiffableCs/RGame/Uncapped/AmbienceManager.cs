namespace Uncapped;

public class AmbienceManager : MonoBehaviour
{
	private IAudioManager _audioManager; //Field offset: 0x20
	private Camera _camera; //Field offset: 0x28
	[SerializeField]
	private GameObject _parentEmitter; //Field offset: 0x30
	private List<AmbientEmitter> _staticEmitters; //Field offset: 0x38

	public GameObject ParentEmitter
	{
		 get { } //Length: 5
	}

	public AmbienceManager() { }

	public GameObject get_ParentEmitter() { }

	public void Init(IGameDependenciesProvider dependencies) { }

	private void MapManager_OnLoadMap(MapLoadedSignal signal) { }

	private void OnPlayerJoined(SimPlayer _) { }

	private void SimEvent_SimulationShutdown(object sender, SimulationShutdownEventArgs args) { }

}

