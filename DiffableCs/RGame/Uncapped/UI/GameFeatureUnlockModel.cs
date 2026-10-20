namespace Uncapped.UI;

public class GameFeatureUnlockModel : IObservableModel
{
	private AccountService _accountService; //Field offset: 0x10

	public GameFeatureUnlockModel(AccountService accountService) { }

	public override void Observe(IModelObserver observer) { }

	public override void Unobserve(IModelObserver observer) { }

}

