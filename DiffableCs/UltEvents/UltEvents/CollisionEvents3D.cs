namespace UltEvents;

[AddComponentMenu("UltEvents/Collision Events 3D")]
[DisallowMultipleComponent]
[HelpURL("https://kybernetik.com.au/ultevents/api/UltEvents/CollisionEvents3D")]
[RequireComponent(typeof(Collider))]
public class CollisionEvents3D : MonoBehaviour
{
	[SerializeField]
	private CollisionEvent3D _CollisionEnterEvent; //Field offset: 0x20
	[SerializeField]
	private CollisionEvent3D _CollisionStayEvent; //Field offset: 0x28
	[SerializeField]
	private CollisionEvent3D _CollisionExitEvent; //Field offset: 0x30

	public CollisionEvent3D CollisionEnterEvent
	{
		 get { } //Length: 171
		 set { } //Length: 82
	}

	public CollisionEvent3D CollisionExitEvent
	{
		 get { } //Length: 171
		 set { } //Length: 82
	}

	public CollisionEvent3D CollisionStayEvent
	{
		 get { } //Length: 171
		 set { } //Length: 82
	}

	public CollisionEvents3D() { }

	public CollisionEvent3D get_CollisionEnterEvent() { }

	public CollisionEvent3D get_CollisionExitEvent() { }

	public CollisionEvent3D get_CollisionStayEvent() { }

	public override void OnCollisionEnter(Collision collision) { }

	public override void OnCollisionExit(Collision collision) { }

	public override void OnCollisionStay(Collision collision) { }

	public void set_CollisionEnterEvent(CollisionEvent3D value) { }

	public void set_CollisionExitEvent(CollisionEvent3D value) { }

	public void set_CollisionStayEvent(CollisionEvent3D value) { }

}

