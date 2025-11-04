namespace Uncapped;

public class ElapsedTimeContextData : IContextData
{
	public float StartTime; //Field offset: 0x10

	public ElapsedTimeContextData() { }

	public override void Release() { }

}

