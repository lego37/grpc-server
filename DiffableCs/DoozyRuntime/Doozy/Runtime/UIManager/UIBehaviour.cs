namespace Doozy.Runtime.UIManager;

public class UIBehaviour : ModyEvent
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<ModyActionRunner> <>9__18_0; //Field offset: 0x8
		public static Func<Name, String> <>9__21_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal void <Execute>b__18_0(ModyActionRunner r) { }

		internal string <GetBehaviourNames>b__21_0(Name name) { }

	}

	internal enum Name
	{
		PointerEnter = 0,
		PointerExit = 1,
		PointerDown = 2,
		PointerUp = 3,
		PointerClick = 4,
		PointerDoubleClick = 5,
		PointerLongClick = 6,
		PointerLeftClick = 7,
		PointerMiddleClick = 8,
		PointerRightClick = 9,
		Selected = 10,
		Deselected = 11,
		Submit = 12,
	}

	private static List<String> s_behaviourNames; //Field offset: 0x0
	private static List<Name> s_behaviours; //Field offset: 0x8
	[SerializeField]
	private Name BehaviourName; //Field offset: 0x28
	[SerializeField]
	private SignalReceiver Receiver; //Field offset: 0x30
	[SerializeField]
	protected float Cooldown; //Field offset: 0x38
	[SerializeField]
	private UISelectable Selectable; //Field offset: 0x40

	public Name behaviourName
	{
		 get { } //Length: 4
	}

	public float cooldown
	{
		 get { } //Length: 6
	}

	public SignalReceiver receiver
	{
		 get { } //Length: 5
	}

	public UISelectable selectable
	{
		 get { } //Length: 5
	}

	public UIBehaviour() { }

	public UIBehaviour(Name behaviourName, GameObject target) { }

	public UIBehaviour ClearSelectable() { }

	public void Connect() { }

	public void Disconnect() { }

	public virtual void Execute(Signal signal = null) { }

	public Name get_behaviourName() { }

	public float get_cooldown() { }

	public SignalReceiver get_receiver() { }

	public UISelectable get_selectable() { }

	public static IEnumerable<String> GetBehaviourNames() { }

	public static IEnumerable<Name> GetBehaviours() { }

	public static ProviderId GetProvideId(Name behaviourName) { }

	public UIBehaviour SetSelectable(UISelectable uiSelectable) { }

}

