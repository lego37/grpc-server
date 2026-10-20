namespace UltEvents;

[AddComponentMenu("UltEvents/Update Events")]
[DisallowMultipleComponent]
[HelpURL("https://kybernetik.com.au/ultevents/api/UltEvents/UpdateEvents")]
public class UpdateEvents : MonoBehaviour
{
	[SerializeField]
	private UltEvent _UpdateEvent; //Field offset: 0x20
	[SerializeField]
	private UltEvent _LateUpdateEvent; //Field offset: 0x28
	[SerializeField]
	private UltEvent _FixedUpdateEvent; //Field offset: 0x30

	public UltEvent FixedUpdateEvent
	{
		 get { } //Length: 219
		 set { } //Length: 82
	}

	public UltEvent LateUpdateEvent
	{
		 get { } //Length: 219
		 set { } //Length: 82
	}

	public UltEvent UpdateEvent
	{
		 get { } //Length: 219
		 set { } //Length: 82
	}

	public UpdateEvents() { }

	public override void FixedUpdate() { }

	public UltEvent get_FixedUpdateEvent() { }

	public UltEvent get_LateUpdateEvent() { }

	public UltEvent get_UpdateEvent() { }

	public override void LateUpdate() { }

	public void set_FixedUpdateEvent(UltEvent value) { }

	public void set_LateUpdateEvent(UltEvent value) { }

	public void set_UpdateEvent(UltEvent value) { }

	public override void Update() { }

}

