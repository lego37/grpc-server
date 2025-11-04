namespace Uncapped;

public struct ComparisonNodeFloat : IComparison<Single>
{
	public float Value; //Field offset: 0x0
	public EqualityOperator EqualityOperator; //Field offset: 0x4
	public LogicOperator LogicOperator; //Field offset: 0x8

	private override EqualityOperator Uncapped.IComparison<System.Single>.EqualityOperator
	{
		private get { } //Length: 4
	}

	private override LogicOperator Uncapped.IComparison<System.Single>.LogicOperator
	{
		private get { } //Length: 4
	}

	private override float Uncapped.IComparison<System.Single>.Target
	{
		private get { } //Length: 5
	}

	private override EqualityOperator Uncapped.IComparison<System.Single>.get_EqualityOperator() { }

	private override LogicOperator Uncapped.IComparison<System.Single>.get_LogicOperator() { }

	private override float Uncapped.IComparison<System.Single>.get_Target() { }

}

