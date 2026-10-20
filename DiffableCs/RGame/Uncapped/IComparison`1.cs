namespace Uncapped;

public interface IComparison
{

	public EqualityOperator EqualityOperator
	{
		 get { } //Length: 0
	}

	public LogicOperator LogicOperator
	{
		 get { } //Length: 0
	}

	public T Target
	{
		 get { } //Length: 0
	}

	public EqualityOperator get_EqualityOperator() { }

	public LogicOperator get_LogicOperator() { }

	public T get_Target() { }

}

