namespace Uncapped;

public class SelectRandomIntParameter : StateMachineBehaviour
{
	[SerializeField]
	[Tooltip("Max (inclusive) value of random selection")]
	private int _maxValue; //Field offset: 0x18
	[SerializeField]
	[Tooltip("Name of int parameter in animator controller")]
	private string _parameterName; //Field offset: 0x20

	public SelectRandomIntParameter() { }

	public virtual void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex) { }

}

