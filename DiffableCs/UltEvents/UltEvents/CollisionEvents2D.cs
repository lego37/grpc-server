namespace UltEvents;

[AddComponentMenu("UltEvents/Collision Events 2D")]
[DisallowMultipleComponent]
[HelpURL("https://kybernetik.com.au/ultevents/api/UltEvents/CollisionEvents2D")]
[RequireComponent(typeof(Collider2D))]
public class CollisionEvents2D : MonoBehaviour
{
	[SerializeField]
	private CollisionEvent2D _CollisionEnterEvent; //Field offset: 0x20
	[SerializeField]
	private CollisionEvent2D _CollisionStayEvent; //Field offset: 0x28
	[SerializeField]
	private CollisionEvent2D _CollisionExitEvent; //Field offset: 0x30

	public CollisionEvent2D CollisionEnterEvent
	{
		 get { } //Length: 171
		 set { } //Length: 82
	}

	public CollisionEvent2D CollisionExitEvent
	{
		 get { } //Length: 171
		 set { } //Length: 82
	}

	public CollisionEvent2D CollisionStayEvent
	{
		 get { } //Length: 171
		 set { } //Length: 82
	}

	public CollisionEvents2D() { }

	public CollisionEvent2D get_CollisionEnterEvent() { }

	public CollisionEvent2D get_CollisionExitEvent() { }

	public CollisionEvent2D get_CollisionStayEvent() { }

	public override void OnCollisionEnter2D(Collision2D collision) { }

	public override void OnCollisionExit2D(Collision2D collision) { }

	public override void OnCollisionStay2D(Collision2D collision) { }

	public void set_CollisionEnterEvent(CollisionEvent2D value) { }

	public void set_CollisionExitEvent(CollisionEvent2D value) { }

	public void set_CollisionStayEvent(CollisionEvent2D value) { }

}

