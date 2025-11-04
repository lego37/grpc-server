namespace Uncapped;

public struct IntStreakTarget : IStreakTarget, IComparison<Int32>
{
	public int Target; //Field offset: 0x0
	public EqualityOperator EqualityOperator; //Field offset: 0x4
	public LogicOperator LogicOperator; //Field offset: 0x8

	private override EqualityOperator Uncapped.IComparison<System.Int32>.EqualityOperator
	{
		private get { } //Length: 4
	}

	private override LogicOperator Uncapped.IComparison<System.Int32>.LogicOperator
	{
		private get { } //Length: 4
	}

	private override int Uncapped.IComparison<System.Int32>.Target
	{
		private get { } //Length: 3
	}

	private override EqualityOperator Uncapped.IComparison<System.Int32>.get_EqualityOperator() { }

	private override LogicOperator Uncapped.IComparison<System.Int32>.get_LogicOperator() { }

	private override int Uncapped.IComparison<System.Int32>.get_Target() { }

}

