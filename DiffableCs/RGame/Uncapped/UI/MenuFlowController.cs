namespace Uncapped.UI;

public class MenuFlowController : IMenuFlowController
{
	[CompilerGenerated]
	private sealed class <>c__8
	{
		public static readonly <>c__8<V> <>9; //Field offset: 0x0
		public static Predicate<ShowUIObject> <>9__8_0; //Field offset: 0x0

		private static <>c__8`1() { }

		public <>c__8`1() { }

		internal bool <Uncapped.UI.IMenuFlowController.TravelToScreen>b__8_0(ShowUIObject x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__9
	{
		public static readonly <>c__9<V> <>9; //Field offset: 0x0
		public static Predicate<ShowUIObject> <>9__9_0; //Field offset: 0x0

		private static <>c__9`1() { }

		public <>c__9`1() { }

		internal bool <Uncapped.UI.IMenuFlowController.TravelToScreen>b__9_0(ShowUIObject x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass10_0
	{
		public UILinkWithModel link; //Field offset: 0x10
		public Predicate<ShowUIObject> <>9__0; //Field offset: 0x18

		public <>c__DisplayClass10_0() { }

		internal bool <Uncapped.UI.IMenuFlowController.TravelToScreen>b__0(ShowUIObject x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass11_0
	{
		public UILink link; //Field offset: 0x10
		public Predicate<ShowUIObject> <>9__0; //Field offset: 0x18

		public <>c__DisplayClass11_0() { }

		internal bool <Uncapped.UI.IMenuFlowController.TravelToScreen>b__0(ShowUIObject x) { }

	}

	private FlowGraph _flowGraph; //Field offset: 0x10
	private FlowNode _travelToNode; //Field offset: 0x18
	private SignalRouter _signalRouter; //Field offset: 0x20

	private override FlowNode Uncapped.UI.IMenuFlowController.TravelToNode
	{
		private get { } //Length: 5
	}

	public MenuFlowController() { }

	private void BackToRootNode() { }

	private void BreadthFirstSearchNode(FlowNode goal) { }

	public void HandleApplicationQuit() { }

	public void Init(SignalRouter signalRouter, FlowGraph flowGraph) { }

	private void OnActiveNodeChanged() { }

	private void TravelToNode(FlowNode goal) { }

	private override IntKey<UIPrefabType> Uncapped.UI.IMenuFlowController.CheckActiveTarget() { }

	private override FlowNode Uncapped.UI.IMenuFlowController.get_TravelToNode() { }

	private override void Uncapped.UI.IMenuFlowController.GoBack() { }

	private override void Uncapped.UI.IMenuFlowController.ReturnToRootNode() { }

	private override void Uncapped.UI.IMenuFlowController.TravelToScreen(object model) { }

	private override void Uncapped.UI.IMenuFlowController.TravelToScreen() { }

	private override void Uncapped.UI.IMenuFlowController.TravelToScreen(UILinkWithModel link) { }

	private override void Uncapped.UI.IMenuFlowController.TravelToScreen(UILink link) { }

}

