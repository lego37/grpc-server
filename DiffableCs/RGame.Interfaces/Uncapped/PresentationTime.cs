namespace Uncapped;

public class PresentationTime : IPresentationTime
{
	public float TimeScale; //Field offset: 0x10
	public float Now; //Field offset: 0x14
	public float NowUnmodified; //Field offset: 0x18
	public float Delta; //Field offset: 0x1C
	public float DeltaUnmodified; //Field offset: 0x20

	private override float Uncapped.IPresentationTime.Delta
	{
		private get { } //Length: 6
	}

	private override float Uncapped.IPresentationTime.DeltaUnmodified
	{
		private get { } //Length: 6
	}

	private override float Uncapped.IPresentationTime.Now
	{
		private get { } //Length: 6
	}

	private override float Uncapped.IPresentationTime.NowUnmodified
	{
		private get { } //Length: 6
	}

	private override float Uncapped.IPresentationTime.TimeScale
	{
		private get { } //Length: 6
	}

	public PresentationTime() { }

	private override float Uncapped.IPresentationTime.get_Delta() { }

	private override float Uncapped.IPresentationTime.get_DeltaUnmodified() { }

	private override float Uncapped.IPresentationTime.get_Now() { }

	private override float Uncapped.IPresentationTime.get_NowUnmodified() { }

	private override float Uncapped.IPresentationTime.get_TimeScale() { }

	public void Update(float deltaTime) { }

}

