namespace Uncapped.Systems;

public class TimeSystem : IGameplaySystem
{
	private HashSet<ITimePresenter> _timePresenters; //Field offset: 0x10
	private List<ITimePresenter> _permanentTimePresenters; //Field offset: 0x18
	private IPresentationTime _presentationTime; //Field offset: 0x20

	public TimeSystem(IGameDependenciesProvider deps) { }

	private void Add(AddTimePresenterSignal time) { }

	private void OnGameSpeedChanged(GameSpeedChangedSignal gameSpeedchanged) { }

	private void OnLocalArmyChanged(LocalArmyChangedSignal signal) { }

	private void Remove(RemoveTimePresenterSignal time) { }

	private void SetTimeScale(float timeScale) { }

	private override void Uncapped.Systems.IGameplaySystem.Reset(ResetMode resetMode) { }

}

