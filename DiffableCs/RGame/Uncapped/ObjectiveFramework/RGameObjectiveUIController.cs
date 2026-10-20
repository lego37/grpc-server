namespace Uncapped.ObjectiveFramework;

public class RGameObjectiveUIController : ObjectiveUIController, ITimelineContextProvider, IInjectGameDependencies
{
	private IGameDependenciesProvider _gameDeps; //Field offset: 0x110
	public AudioContainerSourceComponent IntroAudioContainerSource; //Field offset: 0x118
	public UIFloatingKeyboardDisplay UIFloatingKeyboardDisplay; //Field offset: 0x120

	private override IAudioManager Uncapped.ITimelineContextProvider.AudioManager
	{
		private get { } //Length: 81
	}

	public RGameObjectiveUIController() { }

	public void BindFTUEIntroToDirector(AudioContainer audioContainer) { }

	public void DisplayKeyboardOnDefaultBinding(UIFloatingKeyboardContextValue keyboardInfo) { }

	public virtual void ForceHideAllElementsExceptFader() { }

	public void HideKeyboardDisplay() { }

	private override void Uncapped.IInjectGameDependencies.Inject(IGameDependenciesProvider dependencies) { }

	private override IAudioManager Uncapped.ITimelineContextProvider.get_AudioManager() { }

}

