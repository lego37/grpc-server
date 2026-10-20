namespace Uncapped.UI;

[CreateAssetMenu(fileName = "LoadingTooltips", menuName = "Scriptable Objects/UI/LoadingTooltips")]
[DefaultMember("Item")]
public class LoadingTooltips : ScriptableObject
{
	[RequiredListLength(MinLength = 1)]
	[SerializeField]
	private List<LoadingTooltip> _loadingTooltips; //Field offset: 0x18

	public int Count
	{
		 get { } //Length: 65
	}

	public LoadingTooltip Item
	{
		 get { } //Length: 112
	}

	public LoadingTooltips() { }

	public int get_Count() { }

	public LoadingTooltip get_Item(int index) { }

	public LoadingTooltip GetRandomLoadingTooltip(bool isProvingGroundsActive) { }

	public int IndexOf(LoadingTooltip loadingTooltip) { }

}

