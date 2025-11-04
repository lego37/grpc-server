namespace Uncapped.UI;

public class BindableIntDifferenceOperator : BindableOperator<Int32, Int32, Int32>
{

	public BindableIntDifferenceOperator() { }

	protected virtual int PerformOperation(int firstValue, int secondValue) { }

}

