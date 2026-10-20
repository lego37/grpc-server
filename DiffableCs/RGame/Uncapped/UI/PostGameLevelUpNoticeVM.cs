namespace Uncapped.UI;

public class PostGameLevelUpNoticeVM : ViewModel<PostGameLevelUpNoticeModel>, IInjectMenuDependencies
{
	private string _levelUpText; //Field offset: 0x58
	private string _itemName; //Field offset: 0x60
	private SignalRouter _signalRouter; //Field offset: 0x68

	public private string ItemName
	{
		 get { } //Length: 5
		private set { } //Length: 145
	}

	public private string LevelUpText
	{
		 get { } //Length: 5
		private set { } //Length: 145
	}

	public PostGameLevelUpNoticeVM() { }

	public string get_ItemName() { }

	public string get_LevelUpText() { }

	public override void Inject(IMenuDependenciesProvider dependencies) { }

	public void OnCancel() { }

	public void OnOk() { }

	protected virtual void RefreshViewModel() { }

	private void set_ItemName(string value) { }

	private void set_LevelUpText(string value) { }

}

