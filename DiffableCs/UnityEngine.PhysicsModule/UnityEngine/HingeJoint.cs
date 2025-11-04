namespace UnityEngine;

[NativeClass("Unity::HingeJoint")]
[NativeHeader("Modules/Physics/HingeJoint.h")]
public class HingeJoint : Joint
{

	public float angle
	{
		 get { } //Length: 78
	}

	public bool extendedLimits
	{
		 get { } //Length: 78
		 set { } //Length: 93
	}

	public JointLimits limits
	{
		 get { } //Length: 111
		 set { } //Length: 93
	}

	public JointMotor motor
	{
		 get { } //Length: 104
		 set { } //Length: 93
	}

	public JointSpring spring
	{
		 get { } //Length: 104
		 set { } //Length: 93
	}

	public bool useAcceleration
	{
		 get { } //Length: 78
		 set { } //Length: 93
	}

	public bool useLimits
	{
		 get { } //Length: 78
		 set { } //Length: 93
	}

	public bool useMotor
	{
		 get { } //Length: 78
		 set { } //Length: 93
	}

	public bool useSpring
	{
		 get { } //Length: 78
		 set { } //Length: 93
	}

	public float velocity
	{
		 get { } //Length: 78
	}

	public HingeJoint() { }

	public float get_angle() { }

	public bool get_extendedLimits() { }

	public JointLimits get_limits() { }

	private void get_limits_Injected(out JointLimits ret) { }

	public JointMotor get_motor() { }

	private void get_motor_Injected(out JointMotor ret) { }

	public JointSpring get_spring() { }

	private void get_spring_Injected(out JointSpring ret) { }

	public bool get_useAcceleration() { }

	public bool get_useLimits() { }

	public bool get_useMotor() { }

	public bool get_useSpring() { }

	public float get_velocity() { }

	public void set_extendedLimits(bool value) { }

	public void set_limits(JointLimits value) { }

	private void set_limits_Injected(ref JointLimits value) { }

	public void set_motor(JointMotor value) { }

	private void set_motor_Injected(ref JointMotor value) { }

	public void set_spring(JointSpring value) { }

	private void set_spring_Injected(ref JointSpring value) { }

	public void set_useAcceleration(bool value) { }

	public void set_useLimits(bool value) { }

	public void set_useMotor(bool value) { }

	public void set_useSpring(bool value) { }

}

