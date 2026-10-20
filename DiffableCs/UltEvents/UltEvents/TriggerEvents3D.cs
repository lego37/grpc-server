namespace UltEvents;

[AddComponentMenu("UltEvents/Trigger Events 3D")]
[DisallowMultipleComponent]
[HelpURL("https://kybernetik.com.au/ultevents/api/UltEvents/TriggerEvents3D")]
[RequireComponent(typeof(Collider))]
public class TriggerEvents3D : MonoBehaviour
{
	[SerializeField]
	private TriggerEvent3D _TriggerEnterEvent; //Field offset: 0x20
	[SerializeField]
	private TriggerEvent3D _TriggerStayEvent; //Field offset: 0x28
	[SerializeField]
	private TriggerEvent3D _TriggerExitEvent; //Field offset: 0x30

	public TriggerEvent3D TriggerEnterEvent
	{
		 get { } //Length: 171
		 set { } //Length: 82
	}

	public TriggerEvent3D TriggerExitEvent
	{
		 get { } //Length: 171
		 set { } //Length: 82
	}

	public TriggerEvent3D TriggerStayEvent
	{
		 get { } //Length: 171
		 set { } //Length: 82
	}

	public TriggerEvents3D() { }

	public TriggerEvent3D get_TriggerEnterEvent() { }

	public TriggerEvent3D get_TriggerExitEvent() { }

	public TriggerEvent3D get_TriggerStayEvent() { }

	public override void OnTriggerEnter(Collider collider) { }

	public override void OnTriggerExit(Collider collider) { }

	public override void OnTriggerStay(Collider collider) { }

	public void set_TriggerEnterEvent(TriggerEvent3D value) { }

	public void set_TriggerExitEvent(TriggerEvent3D value) { }

	public void set_TriggerStayEvent(TriggerEvent3D value) { }

}

