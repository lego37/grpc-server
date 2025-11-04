namespace Uncapped.UI;

public class BindableIntSumOperator : BindableOperator<Int32, Int32, Int32>
{

	public BindableIntSumOperator() { }

	protected virtual int PerformOperation(int firstValue, int secondValue) { }

}

