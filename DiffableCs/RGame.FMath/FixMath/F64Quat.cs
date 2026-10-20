namespace FixMath;

public struct F64Quat : IEquatable<F64Quat>
{
	public long RawX; //Field offset: 0x0
	public long RawY; //Field offset: 0x8
	public long RawZ; //Field offset: 0x10
	public long RawW; //Field offset: 0x18

	public static F64Quat Identity
	{
		 get { } //Length: 31
	}

	public F64 W
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	public F64 X
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public F64 Y
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	public F64 Z
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	public F64Quat(F64 x, F64 y, F64 z, F64 w) { }

	public F64Quat(F64Vec3 v, F64 w) { }

	private F64Quat(long x, long y, long z, long w) { }

	public static F64Quat Concatenate(F64Quat value1, F64Quat value2) { }

	public static F64Quat Conjugate(F64Quat a) { }

	public virtual bool Equals(object obj) { }

	public override bool Equals(F64Quat other) { }

	public static F64Quat FromAxisAngle(F64Vec3 axis, F64 angle) { }

	public static F64Quat FromTwoVectors(F64Vec3 a, F64Vec3 b) { }

	public static F64Quat FromYawPitchRoll(F64 yaw_y, F64 pitch_x, F64 roll_z) { }

	public static F64Quat get_Identity() { }

	public F64 get_W() { }

	public F64 get_X() { }

	public F64 get_Y() { }

	public F64 get_Z() { }

	public virtual int GetHashCode() { }

	public static F64Quat Inverse(F64Quat a) { }

	public static F64Quat InverseUnit(F64Quat a) { }

	public static F64 Length(F64Quat a) { }

	public static F64 LengthFast(F64Quat a) { }

	public static F64 LengthFastest(F64Quat a) { }

	public static F64 LengthSqr(F64Quat a) { }

	public static F64Quat Lerp(F64Quat q1, F64Quat q2, F64 t) { }

	public static F64Quat LookAtRotation(F64Vec3 from, F64Vec3 to, F64Vec3 up) { }

	public static F64Quat LookRotation(F64Vec3 dir, F64Vec3 up) { }

	public static F64Quat Multiply(F64Quat value1, F64Quat value2) { }

	public static F64Quat Negate(F64Quat a) { }

	public static F64Quat Normalize(F64Quat a) { }

	public static F64Quat NormalizeFast(F64Quat a) { }

	public static F64Quat NormalizeFastest(F64Quat a) { }

	public static bool op_Equality(F64Quat a, F64Quat b) { }

	public static bool op_Inequality(F64Quat a, F64Quat b) { }

	public static F64Quat op_Multiply(F64Quat a, F64Quat b) { }

	public static F64Vec3 RotateVector(F64Quat rot, F64Vec3 v) { }

	public void set_W(F64 value) { }

	public void set_X(F64 value) { }

	public void set_Y(F64 value) { }

	public void set_Z(F64 value) { }

	public static F64Quat Slerp(F64Quat q1, F64Quat q2, F64 t) { }

	public virtual string ToString() { }

}

