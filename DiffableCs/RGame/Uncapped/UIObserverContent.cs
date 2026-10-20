namespace Uncapped;

public class UIObserverContent : MonoBehaviour, IInjectGameDependencies
{
	[SerializeField]
	private TMP_Text _spectatorCount; //Field offset: 0x20
	[SerializeField]
	private GameObject _observerObject; //Field offset: 0x28
	private GameServerIntegration _gameServerIntegration; //Field offset: 0x30

	public UIObserverContent() { }

	private override void Uncapped.IInjectGameDependencies.Inject(IGameDependenciesProvider dependencies) { }

	public void UpdateSpectatorCount() { }

}

