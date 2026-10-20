namespace Doozy.Runtime.UIManager;

public class UIBehaviours
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<UIBehaviour, Boolean> <>9__15_1; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <AddBehaviour>b__15_1(UIBehaviour b) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass17_0
	{
		public Name behaviourName; //Field offset: 0x10

		public <>c__DisplayClass17_0() { }

		internal bool <HasBehaviour>b__0(UIBehaviour b) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass18_0
	{
		public Name behaviourName; //Field offset: 0x10

		public <>c__DisplayClass18_0() { }

		internal bool <GetBehaviour>b__0(UIBehaviour b) { }

	}

	[SerializeField]
	private List<UIBehaviour> Behaviours; //Field offset: 0x10
	[SerializeField]
	private GameObject SignalSource; //Field offset: 0x18
	[SerializeField]
	private UISelectable Selectable; //Field offset: 0x20

	public List<UIBehaviour> behaviours
	{
		 get { } //Length: 5
	}

	public UISelectable selectable
	{
		 get { } //Length: 5
	}

	public GameObject signalSource
	{
		 get { } //Length: 5
	}

	public UIBehaviours() { }

	public UIBehaviours(GameObject signalSource) { }

	[CompilerGenerated]
	private UIBehaviour <AddBehaviour>b__15_0(Name name) { }

	public UIBehaviour AddBehaviour(Name behaviourName) { }

	public UIBehaviours ClearSelectable() { }

	public UIBehaviours Connect() { }

	private void ConnectBehaviour(UIBehaviour behaviour) { }

	public UIBehaviours Disconnect() { }

	private void DisconnectBehaviour(UIBehaviour behaviour) { }

	public List<UIBehaviour> get_behaviours() { }

	public UISelectable get_selectable() { }

	public GameObject get_signalSource() { }

	public UIBehaviour GetBehaviour(Name behaviourName) { }

	public bool HasBehaviour(Name behaviourName) { }

	public void RemoveBehaviour(Name behaviourName) { }

	public UIBehaviours SetSelectable(UISelectable uiSelectable) { }

	public UIBehaviours SetSignalSource(GameObject target) { }

}

