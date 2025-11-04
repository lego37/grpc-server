namespace Uncapped.UI;

public class RewardGrantedDialogVM : ViewModel<RewardGrantedDialogModel>, IInjectGameDependencies
{
	[SerializeField]
	private RewardDisplayListVM _rewardDisplayList; //Field offset: 0x58
	private ProvingGroundsRuntime _provingGrounds; //Field offset: 0x60
	private BattlePassRuntime _battlePass; //Field offset: 0x68
	private SignalRouter _signalRouter; //Field offset: 0x70

	public RewardGrantedDialogVM() { }

	public void Continue() { }

	public override void Inject(IGameDependenciesProvider dependencies) { }

	protected virtual void RefreshViewModel() { }

}

