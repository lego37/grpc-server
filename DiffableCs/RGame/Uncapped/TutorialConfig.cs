namespace Uncapped;

[CreateAssetMenu(fileName = "TutorialConfig", menuName = "Scriptable Objects/Game Data/Tutorial Config")]
public class TutorialConfig : ScriptableObject
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass12_0
	{
		public TutorialConfig <>4__this; //Field offset: 0x10
		public IMenuDependenciesProvider menuDeps; //Field offset: 0x18
		public IGameDependenciesProvider gameDeps; //Field offset: 0x20

		public <>c__DisplayClass12_0() { }

		internal void <StartDynamicTutorial>b__0(AsyncOperationHandle<GameObject> result) { }

	}

	public AssetReference FtuetutorialData; //Field offset: 0x18
	public IntKey<UnitType> Tutorial1RewardUnit; //Field offset: 0x20
	public IntKey<UnitType> Tutorial2RewardUnit; //Field offset: 0x24
	public ShowUIObject TutorialBotMatchDialog; //Field offset: 0x28
	public AudioContainer FTUEPostTutorialVO_Start; //Field offset: 0x30
	public AudioContainer FTUEPostTutorialVO_Retry; //Field offset: 0x38
	public AssetReference UiDynamicTutorialData; //Field offset: 0x40
	private AsyncOperationHandle<GameObject> _dynamicTutorialController; //Field offset: 0x48
	private UIDynamicTutorialController _tutorialController; //Field offset: 0x68
	private Action _onTutorialLoadComplete; //Field offset: 0x70

	public TutorialConfig() { }

	public void RegisterTutorialLoadCompleteCallback(Action callback) { }

	public void ShutdownDynamicTutorial() { }

	public void StartDynamicTutorial(IMenuDependenciesProvider menuDeps, IGameDependenciesProvider gameDeps, Transform transform) { }

	public void UnregisterTutorialLoadCompleteCallback(Action callback) { }

}

