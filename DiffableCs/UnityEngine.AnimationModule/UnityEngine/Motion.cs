namespace UnityEngine;

[NativeHeader("Modules/Animation/Motion.h")]
public class Motion : object
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private readonly bool <isAnimatorMotion>k__BackingField; //Field offset: 0x18

	public float averageAngularSpeed
	{
		 get { } //Length: 78
	}

	public Vector3 averageSpeed
	{
		 get { } //Length: 104
	}

	public bool isLooping
	{
		[NativeMethod("IsLooping")]
		 get { } //Length: 78
	}

	protected Motion() { }

	public float get_averageAngularSpeed() { }

	public Vector3 get_averageSpeed() { }

	private void get_averageSpeed_Injected(out Vector3 ret) { }

	[NativeMethod("IsLooping")]
	public bool get_isLooping() { }

}

