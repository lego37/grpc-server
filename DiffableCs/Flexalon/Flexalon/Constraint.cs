namespace Flexalon;

public interface Constraint
{

	public GameObject Target
	{
		 get { } //Length: 0
	}

	public void Constrain(FlexalonNode node) { }

	public GameObject get_Target() { }

}

