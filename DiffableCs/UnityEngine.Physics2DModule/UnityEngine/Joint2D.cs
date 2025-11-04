namespace UnityEngine;

[NativeHeader("Modules/Physics2D/Joint2D.h")]
[RequireComponent(typeof(Transform), typeof(Rigidbody2D))]
public class Joint2D : Behaviour
{

	public float breakForce
	{
		 get { } //Length: 78
	}

	public float breakTorque
	{
		 get { } //Length: 78
	}

	public Rigidbody2D connectedBody
	{
		 get { } //Length: 78
	}

	public Vector2 reactionForce
	{
		[NativeMethod("GetReactionForceFixedTime")]
		 get { } //Length: 97
	}

	public float reactionTorque
	{
		[NativeMethod("GetReactionTorqueFixedTime")]
		 get { } //Length: 78
	}

	public float get_breakForce() { }

	public float get_breakTorque() { }

	public Rigidbody2D get_connectedBody() { }

	[NativeMethod("GetReactionForceFixedTime")]
	public Vector2 get_reactionForce() { }

	private void get_reactionForce_Injected(out Vector2 ret) { }

	[NativeMethod("GetReactionTorqueFixedTime")]
	public float get_reactionTorque() { }

}

