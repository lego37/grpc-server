namespace Uncapped.UI;

[RequireComponent(typeof(TMP_InputField))]
public class UIInputFieldSelectBehaviour : UIObject, IInjectMenuDependencies, ICreateHandler
{
	private PlayerInputHandler _playerInputHandler; //Field offset: 0x38

	public UIInputFieldSelectBehaviour() { }

	private void OnDeselect(string _) { }

	private void OnSelect(string _) { }

	private override void Uncapped.Lifecycle.ICreateHandler.Create() { }

	private override void Uncapped.UI.IInjectMenuDependencies.Inject(IMenuDependenciesProvider dependencies) { }

}

