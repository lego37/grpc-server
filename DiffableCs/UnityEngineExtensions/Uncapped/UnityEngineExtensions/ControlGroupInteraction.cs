namespace Uncapped.UnityEngineExtensions;

public class ControlGroupInteraction : IInputInteraction
{
	[Tooltip("Amount of time that we listen for a second tap of the key to consider this as a double tap (i.e. snap camera). This  also controls the amount of time that has to elapse after key down for this to be considered a 'long hold' (i.e. snap camera and track) if TrackOnLongHold is checked")]
	public float TapDelay; //Field offset: 0x10
	[Tooltip("Amount of time that has to elapse after a second (double) tap for this to be considered 'held' (i.e. track camera).")]
	public float SecondTapLongHoldDelay; //Field offset: 0x14
	public bool TrackOnLongHold; //Field offset: 0x18
	[CompilerGenerated]
	private bool <TrackControlGroup>k__BackingField; //Field offset: 0x19
	private InputInteractionContext _activeContext; //Field offset: 0x20

	public private bool TrackControlGroup
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	private static ControlGroupInteraction() { }

	public ControlGroupInteraction() { }

	[CompilerGenerated]
	public bool get_TrackControlGroup() { }

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::BeforeSceneLoad (1))]
	private static void Initialize() { }

	private void OnActionMapActionTriggered(CallbackContext context) { }

	[CompilerGenerated]
	private void set_TrackControlGroup(bool value) { }

	private override void UnityEngine.InputSystem.IInputInteraction.Process(ref InputInteractionContext context) { }

	private override void UnityEngine.InputSystem.IInputInteraction.Reset() { }

}

