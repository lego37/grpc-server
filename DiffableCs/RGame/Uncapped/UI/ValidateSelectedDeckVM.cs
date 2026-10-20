namespace Uncapped.UI;

[RequireComponent(typeof(ValidateDeckVM))]
public class ValidateSelectedDeckVM : ViewModel, IInjectMenuDependencies
{
	private ValidateDeckVM _validateDeckVM; //Field offset: 0x50
	private IDeckSelector _deckSelector; //Field offset: 0x58

	public ValidateSelectedDeckVM() { }

	public virtual void Create() { }

	public virtual void Initialize() { }

	private override void Uncapped.UI.IInjectMenuDependencies.Inject(IMenuDependenciesProvider dependencies) { }

}

