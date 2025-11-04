namespace Uncapped;

public interface ICondition
{

	public LogicOperator LogicOperator
	{
		 get { } //Length: 0
	}

	public IComparable<T> Target
	{
		 get { } //Length: 0
	}

	public LogicOperator get_LogicOperator() { }

	public IComparable<T> get_Target() { }

}

