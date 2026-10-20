namespace Uncapped;

[CreateAssetMenu(menuName = "Events/Void Event Channel")]
public class VoidEventChannelSO : DescriptionBaseSO
{
	public UnityAction OnEventRaised; //Field offset: 0x28

	public VoidEventChannelSO() { }

	public void RaiseEvent() { }

}

