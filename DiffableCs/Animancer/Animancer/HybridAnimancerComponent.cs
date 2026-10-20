namespace Animancer;

[AddComponentMenu("Animancer/Hybrid Animancer Component")]
[HelpURL("https://kybernetik.com.au/animancer/api/Animancer/HybridAnimancerComponent")]
public class HybridAnimancerComponent : NamedAnimancerComponent
{
	[SerializeField]
	[Tooltip("The main Animator Controller that this object will play")]
	private ControllerTransition _Controller; //Field offset: 0x48

	public Vector3 angularVelocity
	{
		 get { } //Length: 138
	}

	public bool applyRootMotion
	{
		 get { } //Length: 90
		 set { } //Length: 106
	}

	public Avatar avatar
	{
		 get { } //Length: 90
		 set { } //Length: 105
	}

	public Vector3 bodyPosition
	{
		 get { } //Length: 148
		 set { } //Length: 134
	}

	public Quaternion bodyRotation
	{
		 get { } //Length: 136
		 set { } //Length: 125
	}

	public ControllerTransition Controller
	{
		 get { } //Length: 5
	}

	public AnimatorControllerPlayable ControllerPlayable
	{
		 get { } //Length: 104
	}

	public AnimatorCullingMode cullingMode
	{
		 get { } //Length: 90
		 set { } //Length: 103
	}

	public Vector3 deltaPosition
	{
		 get { } //Length: 138
	}

	public Quaternion deltaRotation
	{
		 get { } //Length: 126
	}

	public float feetPivotActive
	{
		 get { } //Length: 90
		 set { } //Length: 106
	}

	public bool fireEvents
	{
		 get { } //Length: 90
		 set { } //Length: 106
	}

	public float gravityWeight
	{
		 get { } //Length: 90
	}

	public bool hasBoundPlayables
	{
		 get { } //Length: 90
	}

	public bool hasRootMotion
	{
		 get { } //Length: 90
	}

	public bool hasTransformHierarchy
	{
		 get { } //Length: 90
	}

	public float humanScale
	{
		 get { } //Length: 90
	}

	public bool isHuman
	{
		 get { } //Length: 90
	}

	public bool isInitialized
	{
		 get { } //Length: 90
	}

	public bool isOptimizable
	{
		 get { } //Length: 90
	}

	public bool keepAnimatorStateOnDisable
	{
		 get { } //Length: 90
		 set { } //Length: 106
	}

	public int layerCount
	{
		 get { } //Length: 273
	}

	public bool layersAffectMassCenter
	{
		 get { } //Length: 90
		 set { } //Length: 106
	}

	public float leftFeetBottomHeight
	{
		 get { } //Length: 90
	}

	public bool logWarnings
	{
		 get { } //Length: 90
		 set { } //Length: 106
	}

	public int parameterCount
	{
		 get { } //Length: 273
	}

	public AnimatorControllerParameter[] parameters
	{
		 get { } //Length: 88
	}

	public Vector3 pivotPosition
	{
		 get { } //Length: 138
	}

	public float pivotWeight
	{
		 get { } //Length: 90
	}

	public PlayableGraph playableGraph
	{
		 get { } //Length: 48
	}

	public float rightFeetBottomHeight
	{
		 get { } //Length: 90
	}

	public Vector3 rootPosition
	{
		 get { } //Length: 138
		 set { } //Length: 112
	}

	public Quaternion rootRotation
	{
		 get { } //Length: 126
		 set { } //Length: 103
	}

	public RuntimeAnimatorController runtimeAnimatorController
	{
		 get { } //Length: 66
		 set { } //Length: 145
	}

	public float speed
	{
		 get { } //Length: 90
		 set { } //Length: 106
	}

	public bool stabilizeFeet
	{
		 get { } //Length: 90
		 set { } //Length: 106
	}

	public AnimatorUpdateMode updateMode
	{
		 get { } //Length: 90
		 set { } //Length: 103
	}

	public Vector3 velocity
	{
		 get { } //Length: 138
	}

	public HybridAnimancerComponent() { }

	public void ApplyBuiltinRootMotion() { }

	public AnimancerState CrossFade(string stateName, float fadeDuration = -1, int layer = -1, float normalizedTime = -∞) { }

	public void CrossFade(int stateNameHash, float fadeDuration = -1, int layer = -1, float normalizedTime = -∞) { }

	public AnimancerState CrossFadeInFixedTime(string stateName, float fadeDuration = -1, int layer = -1, float fixedTime = 0) { }

	public void CrossFadeInFixedTime(int stateNameHash, float fadeDuration = -1, int layer = -1, float fixedTime = 0) { }

	public virtual void GatherAnimationClips(ICollection<AnimationClip> clips) { }

	public Vector3 get_angularVelocity() { }

	public bool get_applyRootMotion() { }

	public Avatar get_avatar() { }

	public Vector3 get_bodyPosition() { }

	public Quaternion get_bodyRotation() { }

	public ControllerTransition get_Controller() { }

	public AnimatorControllerPlayable get_ControllerPlayable() { }

	public AnimatorCullingMode get_cullingMode() { }

	public Vector3 get_deltaPosition() { }

	public Quaternion get_deltaRotation() { }

	public float get_feetPivotActive() { }

	public bool get_fireEvents() { }

	public float get_gravityWeight() { }

	public bool get_hasBoundPlayables() { }

	public bool get_hasRootMotion() { }

	public bool get_hasTransformHierarchy() { }

	public float get_humanScale() { }

	public bool get_isHuman() { }

	public bool get_isInitialized() { }

	public bool get_isOptimizable() { }

	public bool get_keepAnimatorStateOnDisable() { }

	public int get_layerCount() { }

	public bool get_layersAffectMassCenter() { }

	public float get_leftFeetBottomHeight() { }

	public bool get_logWarnings() { }

	public int get_parameterCount() { }

	public AnimatorControllerParameter[] get_parameters() { }

	public Vector3 get_pivotPosition() { }

	public float get_pivotWeight() { }

	public PlayableGraph get_playableGraph() { }

	public float get_rightFeetBottomHeight() { }

	public Vector3 get_rootPosition() { }

	public Quaternion get_rootRotation() { }

	public RuntimeAnimatorController get_runtimeAnimatorController() { }

	public float get_speed() { }

	public bool get_stabilizeFeet() { }

	public AnimatorUpdateMode get_updateMode() { }

	public Vector3 get_velocity() { }

	public AnimatorTransitionInfo GetAnimatorTransitionInfo(int layerIndex = 0) { }

	public T GetBehaviour() { }

	public StateMachineBehaviour[] GetBehaviours(int fullPathHash, int layerIndex) { }

	public T[] GetBehaviours() { }

	public Transform GetBoneTransform(HumanBodyBones humanBoneId) { }

	public bool GetBool(int id) { }

	public bool GetBool(string name) { }

	public AnimatorClipInfo[] GetCurrentAnimatorClipInfo(int layerIndex = 0) { }

	public void GetCurrentAnimatorClipInfo(int layerIndex, List<AnimatorClipInfo> clips) { }

	public int GetCurrentAnimatorClipInfoCount(int layerIndex = 0) { }

	public AnimatorStateInfo GetCurrentAnimatorStateInfo(int layerIndex = 0) { }

	public float GetFloat(int id) { }

	public float GetFloat(string name) { }

	public int GetInteger(int id) { }

	public int GetInteger(string name) { }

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

	public bool HasState(int layerIndex, int stateID) { }

	public bool IsInTransition(int layerIndex = 0) { }

	public bool IsParameterControlledByCurve(string name) { }

	public bool IsParameterControlledByCurve(int id) { }

	protected virtual void OnEnable() { }

	protected virtual void OnInitializePlayable() { }

	public void Play(int stateNameHash, int layer = -1, float normalizedTime = -∞) { }

	public AnimancerState Play(string stateName, int layer = -1, float normalizedTime = -∞) { }

	public ControllerState PlayController() { }

	public void PlayInFixedTime(int stateNameHash, int layer = -1, float fixedTime = 0) { }

	public AnimancerState PlayInFixedTime(string stateName, int layer = -1, float fixedTime = 0) { }

	public void Rebind() { }

	public void ResetTrigger(string name) { }

	public void ResetTrigger(int id) { }

	public void set_applyRootMotion(bool value) { }

	public void set_avatar(Avatar value) { }

	public void set_bodyPosition(Vector3 value) { }

	public void set_bodyRotation(Quaternion value) { }

	public void set_cullingMode(AnimatorCullingMode value) { }

	public void set_feetPivotActive(float value) { }

	public void set_fireEvents(bool value) { }

	public void set_keepAnimatorStateOnDisable(bool value) { }

	public void set_layersAffectMassCenter(bool value) { }

	public void set_logWarnings(bool value) { }

	public void set_rootPosition(Vector3 value) { }

	public void set_rootRotation(Quaternion value) { }

	public void set_runtimeAnimatorController(RuntimeAnimatorController value) { }

	public void set_speed(float value) { }

	public void set_stabilizeFeet(bool value) { }

	public void set_updateMode(AnimatorUpdateMode value) { }

	public void SetBoneLocalRotation(HumanBodyBones humanBoneId, Quaternion rotation) { }

	public void SetBool(string name, bool value) { }

	public void SetBool(int id, bool value) { }

	public float SetFloat(string name, float value, float dampTime, float deltaTime, float maxSpeed = ∞) { }

	public void SetFloat(string name, float value) { }

	public void SetFloat(int id, float value) { }

	public float SetFloat(int id, float value, float dampTime, float deltaTime, float maxSpeed = ∞) { }

	public void SetInteger(string name, int value) { }

	public void SetInteger(int id, int value) { }

	public void SetLayerWeight(int layerIndex, float weight) { }

	public void SetTrigger(string name) { }

	public void SetTrigger(int id) { }

}

