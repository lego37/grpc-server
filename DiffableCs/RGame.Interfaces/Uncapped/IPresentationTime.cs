namespace Uncapped;

public interface IPresentationTime
{

	public float Delta
	{
		 get { } //Length: 0
	}

	public float DeltaUnmodified
	{
		 get { } //Length: 0
	}

	public float Now
	{
		 get { } //Length: 0
	}

	public float NowUnmodified
	{
		 get { } //Length: 0
	}

	public float TimeScale
	{
		 get { } //Length: 0
	}

	public float get_Delta() { }

	public float get_DeltaUnmodified() { }

	public float get_Now() { }

	public float get_NowUnmodified() { }

	public float get_TimeScale() { }

}

