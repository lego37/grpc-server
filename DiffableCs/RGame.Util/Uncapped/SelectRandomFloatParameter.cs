namespace Uncapped;

public class SelectRandomFloatParameter : StateMachineBehaviour
{
	[SerializeField]
	[Tooltip("Min (inclusive) value of random selection")]
	private float _minValue; //Field offset: 0x18
	[SerializeField]
	[Tooltip("Max (inclusive) value of random selection")]
	private float _maxValue; //Field offset: 0x1C
	[SerializeField]
	[Tooltip("Name of float parameter in animator controller")]
	private string _parameterName; //Field offset: 0x20

	public SelectRandomFloatParameter() { }

	public virtual void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex) { }

}

