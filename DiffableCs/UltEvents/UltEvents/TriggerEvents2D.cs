namespace UltEvents;

[AddComponentMenu("UltEvents/Trigger Events 2D")]
[DisallowMultipleComponent]
[HelpURL("https://kybernetik.com.au/ultevents/api/UltEvents/TriggerEvents2D")]
[RequireComponent(typeof(Collider2D))]
public class TriggerEvents2D : MonoBehaviour
{
	[SerializeField]
	private TriggerEvent2D _TriggerEnterEvent; //Field offset: 0x20
	[SerializeField]
	private TriggerEvent2D _TriggerStayEvent; //Field offset: 0x28
	[SerializeField]
	private TriggerEvent2D _TriggerExitEvent; //Field offset: 0x30

	public TriggerEvent2D TriggerEnterEvent
	{
		 get { } //Length: 171
		 set { } //Length: 82
	}

	public TriggerEvent2D TriggerExitEvent
	{
		 get { } //Length: 171
		 set { } //Length: 82
	}

	public TriggerEvent2D TriggerStayEvent
	{
		 get { } //Length: 171
		 set { } //Length: 82
	}

	public TriggerEvents2D() { }

	public TriggerEvent2D get_TriggerEnterEvent() { }

	public TriggerEvent2D get_TriggerExitEvent() { }

	public TriggerEvent2D get_TriggerStayEvent() { }

	public override void OnTriggerEnter2D(Collider2D collider) { }

	public override void OnTriggerExit2D(Collider2D collider) { }

	public override void OnTriggerStay2D(Collider2D collider) { }

	public void set_TriggerEnterEvent(TriggerEvent2D value) { }

	public void set_TriggerExitEvent(TriggerEvent2D value) { }

	public void set_TriggerStayEvent(TriggerEvent2D value) { }

}

