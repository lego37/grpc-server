namespace Uncapped.UI;

public interface IMenuFlowController
{

	public FlowNode TravelToNode
	{
		 get { } //Length: 0
	}

	public IntKey<UIPrefabType> CheckActiveTarget() { }

	public FlowNode get_TravelToNode() { }

	public void GoBack() { }

	public void ReturnToRootNode() { }

	public void TravelToScreen(object model) { }

	public void TravelToScreen() { }

	public void TravelToScreen(UILinkWithModel link) { }

	public void TravelToScreen(UILink link) { }

}

