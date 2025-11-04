namespace Animancer;

public interface ITransitionDetailed : ITransition, IHasKey, IPolymorphic
{

	public bool IsLooping
	{
		 get { } //Length: 0
	}

	public bool IsValid
	{
		 get { } //Length: 0
	}

	public float MaximumDuration
	{
		 get { } //Length: 0
	}

	public float NormalizedStartTime
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public float Speed
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public bool get_IsLooping() { }

	public bool get_IsValid() { }

	public float get_MaximumDuration() { }

	public float get_NormalizedStartTime() { }

	public float get_Speed() { }

	public void set_NormalizedStartTime(float value) { }

	public void set_Speed(float value) { }

}

