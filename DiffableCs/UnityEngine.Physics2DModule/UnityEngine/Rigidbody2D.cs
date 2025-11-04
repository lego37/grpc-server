namespace UnityEngine;

[NativeHeader("Modules/Physics2D/Public/Rigidbody2D.h")]
[RequireComponent(typeof(Transform))]
public sealed class Rigidbody2D : Component
{

	public Vector2 velocity
	{
		 get { } //Length: 97
		 set { } //Length: 88
	}

	public Rigidbody2D() { }

	public void AddForce(Vector2 force, ForceMode2D mode) { }

	private void AddForce_Injected(ref Vector2 force, ForceMode2D mode) { }

	public Vector2 get_velocity() { }

	private void get_velocity_Injected(out Vector2 ret) { }

	public void MoveRotation(Quaternion rotation) { }

	[NativeMethod("MoveRotation")]
	private void MoveRotation_Quaternion(Quaternion rotation) { }

	private void MoveRotation_Quaternion_Injected(ref Quaternion rotation) { }

	public void set_velocity(Vector2 value) { }

	private void set_velocity_Injected(ref Vector2 value) { }

}

