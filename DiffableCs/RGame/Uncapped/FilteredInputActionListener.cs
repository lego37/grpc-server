namespace Uncapped;

public class FilteredInputActionListener : MonoBehaviour, IPlayerInputSubscriber, IInjectMenuDependencies, ICreateHandler, IInitializeHandler, IReleaseHandler
{
	[SerializeField]
	private List<InputActionReference> _ignoredInputAction; //Field offset: 0x20
	[SerializeField]
	private UnityEvent _onInputActionTriggered; //Field offset: 0x28
	private PlayerInputHandler _inputHandler; //Field offset: 0x30
	private Dictionary<String, InputActionReference> _ignoredInputActionLookup; //Field offset: 0x38

	public FilteredInputActionListener() { }

	public override void Create() { }

	private void HandleInputActionPerformed(CallbackContext context) { }

	public override void Initialize() { }

	public override void Inject(IMenuDependenciesProvider dependencies) { }

	public override void Release() { }

	public override void SubscribeInputActions(PlayerInputHandler playerInputHandler) { }

	public override void UnsubscribeInputActions(PlayerInputHandler playerInputHandler) { }

}

