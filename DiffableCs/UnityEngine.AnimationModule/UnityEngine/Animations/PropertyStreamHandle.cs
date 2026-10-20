namespace UnityEngine.Animations;

[MovedFrom("UnityEngine.Experimental.Animations")]
[NativeHeader("Modules/Animation/Director/AnimationStreamHandles.h")]
public struct PropertyStreamHandle
{
	private uint m_AnimatorBindingsVersion; //Field offset: 0x0
	private int handleIndex; //Field offset: 0x4
	private int valueArrayIndex; //Field offset: 0x8
	private int bindType; //Field offset: 0xC

	internal uint animatorBindingsVersion
	{
		internal get { } //Length: 5
	}

	private bool createdByNative
	{
		private get { } //Length: 9
	}

	private bool hasBindType
	{
		private get { } //Length: 10
	}

	private bool hasHandleIndex
	{
		private get { } //Length: 10
	}

	private bool hasValueArrayIndex
	{
		private get { } //Length: 10
	}

	private void CheckIsValidAndResolve(ref AnimationStream stream) { }

	internal uint get_animatorBindingsVersion() { }

	private bool get_createdByNative() { }

	private bool get_hasBindType() { }

	private bool get_hasHandleIndex() { }

	private bool get_hasValueArrayIndex() { }

	public bool GetBool(AnimationStream stream) { }

	[NativeMethod(Name = "GetBool", IsThreadSafe = True)]
	private bool GetBoolInternal(ref AnimationStream stream) { }

	private static bool GetBoolInternal_Injected(ref PropertyStreamHandle _unity_self, ref AnimationStream stream) { }

	public float GetFloat(AnimationStream stream) { }

	[NativeMethod(Name = "GetFloat", IsThreadSafe = True)]
	private float GetFloatInternal(ref AnimationStream stream) { }

	private static float GetFloatInternal_Injected(ref PropertyStreamHandle _unity_self, ref AnimationStream stream) { }

	public int GetInt(AnimationStream stream) { }

	[NativeMethod(Name = "GetInt", IsThreadSafe = True)]
	private int GetIntInternal(ref AnimationStream stream) { }

	private static int GetIntInternal_Injected(ref PropertyStreamHandle _unity_self, ref AnimationStream stream) { }

	private bool IsResolvedInternal(ref AnimationStream stream) { }

	private bool IsSameVersionAsStream(ref AnimationStream stream) { }

	private bool IsValidInternal(ref AnimationStream stream) { }

	[NativeMethod(Name = "Resolve", IsThreadSafe = True)]
	private void ResolveInternal(ref AnimationStream stream) { }

	private static void ResolveInternal_Injected(ref PropertyStreamHandle _unity_self, ref AnimationStream stream) { }

}

