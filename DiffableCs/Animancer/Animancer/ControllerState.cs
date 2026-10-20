namespace Animancer;

public class ControllerState : AnimancerState, ICopyable<ControllerState>
{
	internal enum ActionOnStop
	{
		DefaultState = 0,
		RewindTime = 1,
		Continue = 2,
	}

	internal class DampedFloatParameter
	{
		public ParameterID parameter; //Field offset: 0x10
		public float smoothTime; //Field offset: 0x20
		public float currentValue; //Field offset: 0x24
		public float targetValue; //Field offset: 0x28
		public float maxSpeed; //Field offset: 0x2C
		public float velocity; //Field offset: 0x30

		public DampedFloatParameter(ParameterID parameter, float smoothTime, float defaultValue = 0, float maxSpeed = ∞) { }

		public void Apply(ControllerState controller) { }

		public void Apply(ControllerState controller, float deltaTime) { }

	}

	internal interface ITransition : ITransition<ControllerState>, ITransition, IHasKey, IPolymorphic
	{

	}

	[IsReadOnly]
	internal struct ParameterID
	{
		public readonly string Name; //Field offset: 0x0
		public readonly int Hash; //Field offset: 0x8

		public ParameterID(string name) { }

		public ParameterID(int hash) { }

		public ParameterID(string name, int hash) { }

		public static ParameterID op_Implicit(string name) { }

		public static ParameterID op_Implicit(int hash) { }

		public static int op_Implicit(ParameterID parameter) { }

		public virtual string ToString() { }

		[Conditional("UNITY_EDITOR")]
		public void ValidateHasParameter(RuntimeAnimatorController controller, AnimatorControllerParameterType type) { }

	}

	public const float DefaultFadeDuration = -1; //Field offset: 0x0
	private RuntimeAnimatorController _Controller; //Field offset: 0x80
	private AnimatorControllerPlayable _Playable; //Field offset: 0x88
	private ActionOnStop[] _ActionsOnStop; //Field offset: 0x98
	[CompilerGenerated]
	private Int32[] <DefaultStateHashes>k__BackingField; //Field offset: 0xA0
	private AnimatorControllerParameter[] _Parameters; //Field offset: 0xA8
	private Dictionary<Int32, Single> _SmoothingVelocities; //Field offset: 0xB0

	public ActionOnStop[] ActionsOnStop
	{
		 get { } //Length: 8
		 set { } //Length: 176
	}

	public virtual bool ApplyAnimatorIK
	{
		 get { } //Length: 3
		 set { } //Length: 3
	}

	public virtual bool ApplyFootIK
	{
		 get { } //Length: 3
		 set { } //Length: 3
	}

	public RuntimeAnimatorController Controller
	{
		 get { } //Length: 8
		 set { } //Length: 84
	}

	public Int32[] DefaultStateHashes
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 82
	}

	public virtual bool IsLooping
	{
		 get { } //Length: 35
	}

	public int layerCount
	{
		 get { } //Length: 200
	}

	public virtual float Length
	{
		 get { } //Length: 32
	}

	public virtual object MainObject
	{
		 get { } //Length: 8
		 set { } //Length: 169
	}

	public int parameterCount
	{
		 get { } //Length: 200
	}

	public override int ParameterCount
	{
		 get { } //Length: 3
	}

	public AnimatorControllerParameter[] parameters
	{
		 get { } //Length: 839
	}

	public AnimatorControllerPlayable Playable
	{
		 get { } //Length: 14
	}

	public virtual double RawTime
	{
		 get { } //Length: 41
		 set { } //Length: 418
	}

	public ControllerState(RuntimeAnimatorController controller, ActionOnStop[] actionsOnStop) { }

	public ControllerState(RuntimeAnimatorController controller) { }

	private override void Animancer.ICopyable<Animancer.ControllerState>.CopyFrom(ControllerState copyFrom) { }

	public void ApplyActionsOnStop() { }

	[Conditional("UNITY_ASSERTIONS")]
	public void AssertParameterValue(float value, string parameterName = null) { }

	public virtual AnimancerState Clone(AnimancerPlayable root) { }

	public virtual void CopyIKFlags(AnimancerNode copyFrom) { }

	protected virtual void CreatePlayable(out Playable playable) { }

	public void CrossFade(int stateNameHash, float fadeDuration = -1, int layer = -1, float normalizedTime = -∞) { }

	public void CrossFade(string stateName, float fadeDuration = -1, int layer = -1, float normalizedTime = -∞) { }

	public void CrossFadeInFixedTime(string stateName, float fadeDuration = -1, int layer = -1, float fixedTime = 0) { }

	public void CrossFadeInFixedTime(int stateNameHash, float fadeDuration = -1, int layer = -1, float fixedTime = 0) { }

	public virtual void Destroy() { }

	public virtual void GatherAnimationClips(ICollection<AnimationClip> clips) { }

	public void GatherDefaultStates() { }

	public ActionOnStop[] get_ActionsOnStop() { }

	public virtual bool get_ApplyAnimatorIK() { }

	public virtual bool get_ApplyFootIK() { }

	public RuntimeAnimatorController get_Controller() { }

	[CompilerGenerated]
	public Int32[] get_DefaultStateHashes() { }

	public virtual bool get_IsLooping() { }

	public int get_layerCount() { }

	public virtual float get_Length() { }

	public virtual object get_MainObject() { }

	public int get_parameterCount() { }

	public override int get_ParameterCount() { }

	public AnimatorControllerParameter[] get_parameters() { }

	public AnimatorControllerPlayable get_Playable() { }

	public virtual double get_RawTime() { }

	public AnimatorTransitionInfo GetAnimatorTransitionInfo(int layerIndex = 0) { }

	public bool GetBool(int id) { }

	public bool GetBool(string name) { }

	public void GetCurrentAnimatorClipInfo(int layerIndex, List<AnimatorClipInfo> clips) { }

	public AnimatorClipInfo[] GetCurrentAnimatorClipInfo(int layerIndex = 0) { }

	public int GetCurrentAnimatorClipInfoCount(int layerIndex = 0) { }

	public AnimatorStateInfo GetCurrentAnimatorStateInfo(int layerIndex = 0) { }

	public static float GetFadeDuration(float fadeDuration) { }

	public float GetFloat(int id) { }

	public float GetFloat(string name) { }

	public int GetInteger(string name) { }

	public int GetInteger(int id) { }

	public int GetLayerCount() { }

	public int GetLayerIndex(string layerName) { }

	public string GetLayerName(int layerIndex) { }

	public float GetLayerWeight(int layerIndex) { }

	public void GetNextAnimatorClipInfo(int layerIndex, List<AnimatorClipInfo> clips) { }

	public AnimatorClipInfo[] GetNextAnimatorClipInfo(int layerIndex = 0) { }

	public int GetNextAnimatorClipInfoCount(int layerIndex = 0) { }

	public AnimatorStateInfo GetNextAnimatorStateInfo(int layerIndex = 0) { }

	public AnimatorControllerParameter GetParameter(int index) { }

	public int GetParameterCount() { }

	public override int GetParameterHash(int index) { }

	public AnimatorStateInfo GetStateInfo(int layerIndex) { }

	public bool HasState(int layerIndex, int stateID) { }

	public bool IsInTransition(int layerIndex = 0) { }

	public bool IsParameterControlledByCurve(string name) { }

	public bool IsParameterControlledByCurve(int id) { }

	public void Play(int stateNameHash, int layer = -1, float normalizedTime = -∞) { }

	public void Play(string stateName, int layer = -1, float normalizedTime = -∞) { }

	public void PlayInFixedTime(string stateName, int layer = -1, float fixedTime = 0) { }

	public void PlayInFixedTime(int stateNameHash, int layer = -1, float fixedTime = 0) { }

	public virtual void RecreatePlayable() { }

	public void ResetTrigger(int id) { }

	public void ResetTrigger(string name) { }

	public void set_ActionsOnStop(ActionOnStop[] value) { }

	public virtual void set_ApplyAnimatorIK(bool value) { }

	public virtual void set_ApplyFootIK(bool value) { }

	public void set_Controller(RuntimeAnimatorController value) { }

	[CompilerGenerated]
	public void set_DefaultStateHashes(Int32[] value) { }

	public virtual void set_MainObject(object value) { }

	public virtual void set_RawTime(double value) { }

	public void SetBool(string name, bool value) { }

	public void SetBool(int id, bool value) { }

	public float SetFloat(int id, float value, float dampTime, float deltaTime, float maxSpeed = ∞) { }

	public float SetFloat(string name, float value, float dampTime, float deltaTime, float maxSpeed = ∞) { }

	public void SetFloat(string name, float value) { }

	public void SetFloat(int id, float value) { }

	public void SetInteger(string name, int value) { }

	public void SetInteger(int id, int value) { }

	public void SetLayerWeight(int layerIndex, float weight) { }

	public void SetTrigger(string name) { }

	public void SetTrigger(int id) { }

	public virtual void Stop() { }

}

