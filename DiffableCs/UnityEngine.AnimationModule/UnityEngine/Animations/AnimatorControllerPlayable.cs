namespace UnityEngine.Animations;

[NativeHeader("Modules/Animation/ScriptBindings/AnimatorControllerPlayable.bindings.h")]
[NativeHeader("Modules/Animation/Director/AnimatorControllerPlayable.h")]
[NativeHeader("Modules/Animation/RuntimeAnimatorController.h")]
[NativeHeader("Modules/Animation/ScriptBindings/Animator.bindings.h")]
[NativeHeader("Modules/Animation/AnimatorInfo.h")]
[RequiredByNativeCode]
[StaticAccessor("AnimatorControllerPlayableBindings", StaticAccessorType::DoubleColon (2))]
public struct AnimatorControllerPlayable : IPlayable, IEquatable<AnimatorControllerPlayable>
{
	private static readonly AnimatorControllerPlayable m_NullPlayable; //Field offset: 0x0
	private PlayableHandle m_Handle; //Field offset: 0x0

	private static AnimatorControllerPlayable() { }

	internal AnimatorControllerPlayable(PlayableHandle handle) { }

	public static AnimatorControllerPlayable Create(PlayableGraph graph, RuntimeAnimatorController controller) { }

	private static PlayableHandle CreateHandle(PlayableGraph graph, RuntimeAnimatorController controller) { }

	[NativeThrows]
	private static bool CreateHandleInternal(PlayableGraph graph, RuntimeAnimatorController controller, ref PlayableHandle handle) { }

	private static bool CreateHandleInternal_Injected(ref PlayableGraph graph, RuntimeAnimatorController controller, ref PlayableHandle handle) { }

	public void CrossFade(int stateNameHash, float transitionDuration, int layer, float normalizedTime) { }

	public void CrossFade(string stateName, float transitionDuration, int layer, float normalizedTime) { }

	public void CrossFadeInFixedTime(string stateName, float transitionDuration, int layer, float fixedTime) { }

	public void CrossFadeInFixedTime(int stateNameHash, float transitionDuration, int layer, float fixedTime) { }

	[NativeThrows]
	private static void CrossFadeInFixedTimeInternal(ref PlayableHandle handle, int stateNameHash, float transitionDuration, int layer, float fixedTime) { }

	[NativeThrows]
	private static void CrossFadeInternal(ref PlayableHandle handle, int stateNameHash, float transitionDuration, int layer, float normalizedTime) { }

	public override bool Equals(AnimatorControllerPlayable other) { }

	[NativeThrows]
	private static int GetAnimatorClipInfoCountInternal(ref PlayableHandle handle, int layerIndex, bool current) { }

	[NativeThrows]
	private static void GetAnimatorClipInfoInternal(ref PlayableHandle handle, int layerIndex, bool isCurrent, object clips) { }

	public AnimatorTransitionInfo GetAnimatorTransitionInfo(int layerIndex) { }

	[NativeThrows]
	private static AnimatorTransitionInfo GetAnimatorTransitionInfoInternal(ref PlayableHandle handle, int layerIndex) { }

	private static void GetAnimatorTransitionInfoInternal_Injected(ref PlayableHandle handle, int layerIndex, out AnimatorTransitionInfo ret) { }

	public bool GetBool(int id) { }

	public bool GetBool(string name) { }

	[NativeThrows]
	private static bool GetBoolID(ref PlayableHandle handle, int id) { }

	[NativeThrows]
	private static bool GetBoolString(ref PlayableHandle handle, string name) { }

	public void GetCurrentAnimatorClipInfo(int layerIndex, List<AnimatorClipInfo> clips) { }

	public AnimatorClipInfo[] GetCurrentAnimatorClipInfo(int layerIndex) { }

	public int GetCurrentAnimatorClipInfoCount(int layerIndex) { }

	[NativeThrows]
	private static AnimatorClipInfo[] GetCurrentAnimatorClipInfoInternal(ref PlayableHandle handle, int layerIndex) { }

	public AnimatorStateInfo GetCurrentAnimatorStateInfo(int layerIndex) { }

	[NativeThrows]
	private static AnimatorStateInfo GetCurrentAnimatorStateInfoInternal(ref PlayableHandle handle, int layerIndex) { }

	private static void GetCurrentAnimatorStateInfoInternal_Injected(ref PlayableHandle handle, int layerIndex, out AnimatorStateInfo ret) { }

	public float GetFloat(string name) { }

	public float GetFloat(int id) { }

	[NativeThrows]
	private static float GetFloatID(ref PlayableHandle handle, int id) { }

	[NativeThrows]
	private static float GetFloatString(ref PlayableHandle handle, string name) { }

	public override PlayableHandle GetHandle() { }

	public int GetInteger(int id) { }

	public int GetInteger(string name) { }

	[NativeThrows]
	private static int GetIntegerID(ref PlayableHandle handle, int id) { }

	[NativeThrows]
	private static int GetIntegerString(ref PlayableHandle handle, string name) { }

	public int GetLayerCount() { }

	[NativeThrows]
	private static int GetLayerCountInternal(ref PlayableHandle handle) { }

	public int GetLayerIndex(string layerName) { }

	[NativeThrows]
	private static int GetLayerIndexInternal(ref PlayableHandle handle, string layerName) { }

	public string GetLayerName(int layerIndex) { }

	[NativeThrows]
	private static string GetLayerNameInternal(ref PlayableHandle handle, int layerIndex) { }

	public float GetLayerWeight(int layerIndex) { }

	[NativeThrows]
	private static float GetLayerWeightInternal(ref PlayableHandle handle, int layerIndex) { }

	public void GetNextAnimatorClipInfo(int layerIndex, List<AnimatorClipInfo> clips) { }

	public AnimatorClipInfo[] GetNextAnimatorClipInfo(int layerIndex) { }

	public int GetNextAnimatorClipInfoCount(int layerIndex) { }

	[NativeThrows]
	private static AnimatorClipInfo[] GetNextAnimatorClipInfoInternal(ref PlayableHandle handle, int layerIndex) { }

	public AnimatorStateInfo GetNextAnimatorStateInfo(int layerIndex) { }

	[NativeThrows]
	private static AnimatorStateInfo GetNextAnimatorStateInfoInternal(ref PlayableHandle handle, int layerIndex) { }

	private static void GetNextAnimatorStateInfoInternal_Injected(ref PlayableHandle handle, int layerIndex, out AnimatorStateInfo ret) { }

	public AnimatorControllerParameter GetParameter(int index) { }

	public int GetParameterCount() { }

	[NativeThrows]
	private static int GetParameterCountInternal(ref PlayableHandle handle) { }

	[NativeThrows]
	private static AnimatorControllerParameter GetParameterInternal(ref PlayableHandle handle, int index) { }

	public bool HasState(int layerIndex, int stateID) { }

	[NativeThrows]
	private static bool HasStateInternal(ref PlayableHandle handle, int layerIndex, int stateID) { }

	public bool IsInTransition(int layerIndex) { }

	[NativeThrows]
	private static bool IsInTransitionInternal(ref PlayableHandle handle, int layerIndex) { }

	public bool IsParameterControlledByCurve(string name) { }

	public bool IsParameterControlledByCurve(int id) { }

	[NativeThrows]
	private static bool IsParameterControlledByCurveID(ref PlayableHandle handle, int id) { }

	[NativeThrows]
	private static bool IsParameterControlledByCurveString(ref PlayableHandle handle, string name) { }

	public static Playable op_Implicit(AnimatorControllerPlayable playable) { }

	public void Play(int stateNameHash, int layer, float normalizedTime) { }

	public void Play(string stateName, int layer, float normalizedTime) { }

	public void PlayInFixedTime(string stateName, int layer, float fixedTime) { }

	public void PlayInFixedTime(int stateNameHash, int layer, float fixedTime) { }

	[NativeThrows]
	private static void PlayInFixedTimeInternal(ref PlayableHandle handle, int stateNameHash, int layer, float fixedTime) { }

	[NativeThrows]
	private static void PlayInternal(ref PlayableHandle handle, int stateNameHash, int layer, float normalizedTime) { }

	public void ResetTrigger(string name) { }

	public void ResetTrigger(int id) { }

	[NativeThrows]
	private static void ResetTriggerID(ref PlayableHandle handle, int id) { }

	[NativeThrows]
	private static void ResetTriggerString(ref PlayableHandle handle, string name) { }

	public void SetBool(string name, bool value) { }

	public void SetBool(int id, bool value) { }

	[NativeThrows]
	private static void SetBoolID(ref PlayableHandle handle, int id, bool value) { }

	[NativeThrows]
	private static void SetBoolString(ref PlayableHandle handle, string name, bool value) { }

	public void SetFloat(string name, float value) { }

	public void SetFloat(int id, float value) { }

	[NativeThrows]
	private static void SetFloatID(ref PlayableHandle handle, int id, float value) { }

	[NativeThrows]
	private static void SetFloatString(ref PlayableHandle handle, string name, float value) { }

	public void SetHandle(PlayableHandle handle) { }

	public void SetInteger(int id, int value) { }

	public void SetInteger(string name, int value) { }

	[NativeThrows]
	private static void SetIntegerID(ref PlayableHandle handle, int id, int value) { }

	[NativeThrows]
	private static void SetIntegerString(ref PlayableHandle handle, string name, int value) { }

	public void SetLayerWeight(int layerIndex, float weight) { }

	[NativeThrows]
	private static void SetLayerWeightInternal(ref PlayableHandle handle, int layerIndex, float weight) { }

	public void SetTrigger(int id) { }

	public void SetTrigger(string name) { }

	[NativeThrows]
	private static void SetTriggerID(ref PlayableHandle handle, int id) { }

	[NativeThrows]
	private static void SetTriggerString(ref PlayableHandle handle, string name) { }

	[ThreadSafe]
	private static int StringToHash(string name) { }

}

