namespace Uncapped.UI;

public class BattlepassFinalRewardVM : ViewModel, IInjectMenuDependencies
{
	[SerializeField]
	private ProgressionVM _battlepassVM; //Field offset: 0x50
	private SignalRouter _signalRouter; //Field offset: 0x58
	private bool _isSelected; //Field offset: 0x60

	public bool IsSelected
	{
		 get { } //Length: 5
		 set { } //Length: 146
	}

	public BattlepassFinalRewardVM() { }

	public bool get_IsSelected() { }

	public virtual void Initialize() { }

	public override void Inject(IMenuDependenciesProvider dependencies) { }

	private void OnBattlepassFinalRewardSelected(BattlepassFinalRewardSelectedSignal _) { }

	public void OnRewardItemSelected() { }

	public virtual void Release() { }

	public void set_IsSelected(bool value) { }

	private void UpdateCurrentSelectedItem(SelectedProgressionRewardItemChangedSignal signal) { }

}

