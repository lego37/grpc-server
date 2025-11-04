namespace Animancer;

[Extension]
public static class AnimancerUtilities
{
	public const bool IsAnimancerPro = True; //Field offset: 0x0

	[Extension]
	public static T AddAnimancerComponent(Animator animator) { }

	[Conditional("UNITY_ASSERTIONS")]
	public static void Assert(bool condition, object message) { }

	[Extension]
	public static void CalculateThresholdsFromAverageVelocityXZ(MixerState<Vector2> mixer) { }

	[Extension]
	public static T Clone(T original) { }

	public static NativeArray<TransformStreamHandle> ConvertToTransformStreamHandles(IList<Transform> transforms, Animator animator) { }

	public static void CopyExactArray(T[] copyFrom, ref T[] copyTo) { }

	public static void CopyParameterValue(AnimatorControllerPlayable copyFrom, AnimatorControllerPlayable copyTo, AnimatorControllerParameter parameter) { }

	public static void CopyParameterValue(Animator copyFrom, Animator copyTo, AnimatorControllerParameter parameter) { }

	public static NativeArray<T> CreateNativeReference() { }

	[Extension]
	public static AnimancerState CreateStateAndApply(ITransition transition, AnimancerPlayable root = null) { }

	public static ArgumentException CreateUnsupportedArgumentException(T value) { }

	[Conditional("UNITY_EDITOR")]
	[Extension]
	public static void EditModePlay(AnimationClip clip, Component component) { }

	[Conditional("UNITY_EDITOR")]
	[Extension]
	public static void EditModeSampleAnimation(AnimationClip clip, Component component, float time = 0) { }

	[Extension]
	public static void Gather(ICollection<AnimationClip> clips, IEnumerable<AnimationClip> gatherFrom) { }

	[Extension]
	public static void Gather(ICollection<AnimationClip> clips, IList<AnimationClip> gatherFrom) { }

	[Extension]
	public static void Gather(ICollection<AnimationClip> clips, AnimationClip clip) { }

	[Extension]
	public static void GatherFromAsset(ICollection<AnimationClip> clips, PlayableAsset asset) { }

	[Extension]
	public static bool GatherFromSource(ICollection<AnimationClip> clips, object source) { }

	[Extension]
	public static void GatherFromSource(ICollection<AnimationClip> clips, IEnumerable source) { }

	[Extension]
	public static void GatherFromSource(ICollection<AnimationClip> clips, IAnimationClipSource source) { }

	private static void GatherFromTracks(ICollection<AnimationClip> clips, IEnumerable tracks) { }

	[Extension]
	public static T GetComponentInParentOrChildren(GameObject gameObject) { }

	[Extension]
	public static bool GetComponentInParentOrChildren(GameObject gameObject, ref T component) { }

	[Extension]
	public static T GetOrAddAnimancerComponent(Animator animator) { }

	public static object GetParameterValue(Animator animator, AnimatorControllerParameter parameter) { }

	public static object GetParameterValue(AnimatorControllerPlayable playable, AnimatorControllerParameter parameter) { }

	public static string GetUnsupportedMessage(T value) { }

	public static object GetWrappedObject(object wrapper) { }

	public static bool HasEvent(AnimationClip clip, string functionName) { }

	public static bool HasEvent(IAnimationClipCollection source, string functionName) { }

	[Extension]
	public static bool IsFinite(float value) { }

	[Extension]
	public static bool IsFinite(double value) { }

	[Extension]
	public static bool IsFinite(Vector2 value) { }

	[Extension]
	public static bool IsNullOrEmpty(T[] array) { }

	[Extension]
	public static bool IsValid(ITransitionDetailed transition) { }

	[Extension]
	public static bool IsValid(AnimancerNode node) { }

	[Extension]
	public static bool IsValid(ITransition transition) { }

	public static void RemovePlayable(Playable playable, bool destroy = true) { }

	public static float Round(float value) { }

	public static float Round(float value, float multiple) { }

	[Conditional("UNITY_EDITOR")]
	public static void SetDirty(object target) { }

	public static bool SetLength(ref T[] array, int length) { }

	public static void SetParameterValue(AnimatorControllerPlayable playable, AnimatorControllerParameter parameter, object value) { }

	public static void SetParameterValue(Animator animator, AnimatorControllerParameter parameter, object value) { }

	[Extension]
	public static void Swap(T[] array, int a, int b) { }

	public static string ToStringOrNull(object obj) { }

	public static bool TryGetAverageAngularSpeed(object motion, out float averageAngularSpeed) { }

	public static bool TryGetAverageVelocity(object motion, out Vector3 averageVelocity) { }

	public static bool TryGetFrameRate(object clipSource, out float frameRate) { }

	public static bool TryGetIsLooping(object motionOrTransition, out bool isLooping) { }

	public static bool TryGetLength(object motionOrTransition, out float length) { }

	public static bool TryGetWrappedObject(object wrapper, out T wrapped) { }

	public static float Wrap(float value, float length) { }

	public static float Wrap01(float value) { }

}

