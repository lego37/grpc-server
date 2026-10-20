namespace Uncapped;

public class UIPostGameController : MonoBehaviour, IUIRoot, IInjectGameDependencies, IInjectMenuDependencies, ICreateHandler, IDestroyHandler
{
	private class AdditionalRewardsState : BasePostGameFSMState
	{
		private RewardGrantedDialogVM _rewardGrantedDialogVM; //Field offset: 0x28

		public AdditionalRewardsState() { }

		public virtual void TransitionIn() { }

		public virtual void TransitionOut() { }

		public virtual FSMStatus Update() { }

	}

	private abstract class BasePostGameFSMState : FSMState<UIPostGameController>
	{
		protected PostGameScreens _nextScreen; //Field offset: 0x20

		protected BasePostGameFSMState() { }

		private void OnPostGameFlowSignal(UIPostGameFlowSignal signal) { }

		public virtual void TransitionIn() { }

		public virtual void TransitionOut() { }

	}

	private class BattlepassState : BasePostGameFSMState
	{
		private BattlepassPostGameVM _postGameBattlepassVM; //Field offset: 0x28

		public BattlepassState() { }

		public virtual void TransitionIn() { }

		public virtual void TransitionOut() { }

		public virtual FSMStatus Update() { }

	}

	private class MatchResultState : BasePostGameFSMState
	{
		private MatchResultVM _matchResultVM; //Field offset: 0x28

		public MatchResultState() { }

		private MatchResultModel BuildMatchResultModel() { }

		public virtual void TransitionIn() { }

		public virtual void TransitionOut() { }

		public virtual FSMStatus Update() { }

	}

	private class ProvingGroundsState : BasePostGameFSMState
	{
		private ProvingGroundsMatchResultController _provingGroundsResultVM; //Field offset: 0x28

		public ProvingGroundsState() { }

		public virtual void TransitionIn() { }

		public virtual void TransitionOut() { }

		public virtual FSMStatus Update() { }

	}

	private class QuestProgressState : BasePostGameFSMState
	{
		private QuestProgressVM _questProgressVM; //Field offset: 0x28

		public QuestProgressState() { }

		private QuestProgressModel BuildQuestProgressModel() { }

		public virtual void TransitionIn() { }

		public virtual void TransitionOut() { }

		public virtual FSMStatus Update() { }

	}

	private class RankPromotionState : BasePostGameFSMState
	{
		private LeaguePromotionVM _leaguePromotionVM; //Field offset: 0x28
		private AudioOwner _audioOwner; //Field offset: 0x30

		public RankPromotionState() { }

		public virtual void TransitionIn() { }

		public virtual void TransitionOut() { }

		public virtual FSMStatus Update() { }

	}

	[SerializeField]
	private ShowUIObject<ProvingGroundsTrainingTipsVM> _showProvingGroundsTips; //Field offset: 0x20
	[SerializeField]
	private ShowUIObject<MatchResultVM> _showMatchResultContent; //Field offset: 0x28
	[SerializeField]
	private ShowUIObject<QuestProgressVM> _showQuestProgressContent; //Field offset: 0x30
	[SerializeField]
	private ShowUIObject<BattlepassPostGameVM> _showBattlepassContent; //Field offset: 0x38
	[SerializeField]
	private ShowUIObject<ProvingGroundsMatchResultController> _showProvingGroundsResultContent; //Field offset: 0x40
	[SerializeField]
	private ShowUIObject<LeaguePromotionVM> _showLeaguePromotion; //Field offset: 0x48
	[SerializeField]
	private ShowUIObject<RewardGrantedDialogVM> _showAdditionalRewardsGranted; //Field offset: 0x50
	[SerializeField]
	private IntKey<Entitlement> _rewardCurrencyType; //Field offset: 0x58
	[SerializeField]
	[Tooltip("Responses to trigger when the new Rank emblem is shown after being promoted.")]
	[UIEventConfig]
	private UIEventConfigList _onRankUp; //Field offset: 0x60
	private IUIObjectPool _uiPool; //Field offset: 0x68
	private MatchDataManager _matchData; //Field offset: 0x70
	private IAudioManager _audioManager; //Field offset: 0x78
	private ServiceManager _serviceManager; //Field offset: 0x80
	private SignalRouter _signalRouter; //Field offset: 0x88
	private FSM<UIPostGameController> _fsm; //Field offset: 0x90
	private MatchResultState _matchResultState; //Field offset: 0x98
	private RankPromotionState _rankPromotionState; //Field offset: 0xA0
	private ProvingGroundsState _provingGroundsState; //Field offset: 0xA8
	private QuestProgressState _questProgressState; //Field offset: 0xB0
	private BattlepassState _battlepassState; //Field offset: 0xB8
	private AdditionalRewardsState _additionalRewardsState; //Field offset: 0xC0

	public override Transform Root
	{
		 get { } //Length: 78
	}

	public UIPostGameController() { }

	public override Transform get_Root() { }

	public void Initialize() { }

	private void OnEnterCustomGameLobbySignal(EnterCustomGameLobbySignal _) { }

	private void OnShowLoadingScreen(ShowLoadingScreenSignal signal) { }

	public void ProcessUpdate() { }

	public void Release() { }

	private void Release(bool clearBotGameSetting) { }

	private override void Uncapped.IInjectGameDependencies.Inject(IGameDependenciesProvider dependencies) { }

	private override void Uncapped.Lifecycle.ICreateHandler.Create() { }

	private override void Uncapped.Lifecycle.IDestroyHandler.Destroy() { }

	private override void Uncapped.UI.IInjectMenuDependencies.Inject(IMenuDependenciesProvider dependencies) { }

}

