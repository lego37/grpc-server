namespace UltEvents;

[AddComponentMenu("UltEvents/Ult Event Holder")]
[HelpURL("https://kybernetik.com.au/ultevents/api/UltEvents/UltEventHolder")]
public class UltEventHolder : MonoBehaviour
{
	[SerializeField]
	private UltEvent _Event; //Field offset: 0x20

	public UltEvent Event
	{
		 get { } //Length: 219
		 set { } //Length: 82
	}

	public UltEventHolder() { }

	public UltEvent get_Event() { }

	public override void Invoke() { }

	public void set_Event(UltEvent value) { }

}

