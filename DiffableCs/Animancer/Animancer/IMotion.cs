namespace Animancer;

public interface IMotion
{

	public float AverageAngularSpeed
	{
		 get { } //Length: 0
	}

	public Vector3 AverageVelocity
	{
		 get { } //Length: 0
	}

	public float get_AverageAngularSpeed() { }

	public Vector3 get_AverageVelocity() { }

}

