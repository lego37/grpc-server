namespace UnityEngine.Animations;

[NativeHeader("Modules/Animation/ScriptBindings/AnimationClipPlayable.bindings.h")]
[NativeHeader("Modules/Animation/Director/AnimationClipPlayable.h")]
[RequiredByNativeCode]
[StaticAccessor("AnimationClipPlayableBindings", StaticAccessorType::DoubleColon (2))]
public struct AnimationClipPlayable : IPlayable, IEquatable<AnimationClipPlayable>
{
	private PlayableHandle m_Handle; //Field offset: 0x0

	internal AnimationClipPlayable(PlayableHandle handle) { }

	public static AnimationClipPlayable Create(PlayableGraph graph, AnimationClip clip) { }

	private static PlayableHandle CreateHandle(PlayableGraph graph, AnimationClip clip) { }

	[NativeThrows]
	private static bool CreateHandleInternal(PlayableGraph graph, AnimationClip clip, ref PlayableHandle handle) { }

	private static bool CreateHandleInternal_Injected(ref PlayableGraph graph, AnimationClip clip, ref PlayableHandle handle) { }

	public override bool Equals(AnimationClipPlayable other) { }

	public bool GetApplyFootIK() { }

	[NativeThrows]
	private static bool GetApplyFootIKInternal(ref PlayableHandle handle) { }

	public bool GetApplyPlayableIK() { }

	[NativeThrows]
	private static bool GetApplyPlayableIKInternal(ref PlayableHandle handle) { }

	public override PlayableHandle GetHandle() { }

	public static AnimationClipPlayable op_Explicit(Playable playable) { }

	public static Playable op_Implicit(AnimationClipPlayable playable) { }

	public void SetApplyFootIK(bool value) { }

	[NativeThrows]
	private static void SetApplyFootIKInternal(ref PlayableHandle handle, bool value) { }

	public void SetApplyPlayableIK(bool value) { }

	[NativeThrows]
	private static void SetApplyPlayableIKInternal(ref PlayableHandle handle, bool value) { }

	internal void SetLoopTime(bool value) { }

	[NativeThrows]
	private static void SetLoopTimeInternal(ref PlayableHandle handle, bool value) { }

	internal void SetOverrideLoopTime(bool value) { }

	[NativeThrows]
	private static void SetOverrideLoopTimeInternal(ref PlayableHandle handle, bool value) { }

	internal void SetRemoveStartOffset(bool value) { }

	[NativeThrows]
	private static void SetRemoveStartOffsetInternal(ref PlayableHandle handle, bool value) { }

}

