namespace MagicaCloth2;

public class TimeSpan
{
	private string name; //Field offset: 0x10
	private DateTime stime; //Field offset: 0x18
	private DateTime etime; //Field offset: 0x20

	public TimeSpan() { }

	public TimeSpan(string name) { }

	public void DebugLog() { }

	public void Finish() { }

	public void Start() { }

	public virtual string ToString() { }

	public double TotalMilliSeconds() { }

	public double TotalSeconds() { }

}

