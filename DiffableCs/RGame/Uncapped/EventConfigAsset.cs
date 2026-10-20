namespace Uncapped;

[CreateAssetMenu(fileName = "EventConfigAsset", menuName = "Scriptable Objects/EventData/Event Config Asset", order = -1)]
public class EventConfigAsset : ScriptableObject
{
	public UnitStateEvent[] Events; //Field offset: 0x18

	public EventConfigAsset() { }

	public void DummyTriggerPresentationLabelId(int _) { }

}

