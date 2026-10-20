namespace Uncapped.UI;

public class BindableBoolLogicOperator : BindableOperator<Boolean, Boolean, Boolean>
{
	[SerializeField]
	private LogicOperator _logicOperator; //Field offset: 0x58

	public BindableBoolLogicOperator() { }

	protected virtual bool PerformOperation(bool firstValue, bool secondValue) { }

}

