namespace Uncapped.UI;

public class BindableIntComaprisonOperator : BindableOperator<Int32, Int32, Boolean>
{
	[SerializeField]
	private EqualityOperator _comparisonOperator; //Field offset: 0x60

	public BindableIntComaprisonOperator() { }

	protected virtual bool PerformOperation(int firstValue, int secondValue) { }

}

