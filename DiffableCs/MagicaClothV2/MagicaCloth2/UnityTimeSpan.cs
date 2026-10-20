namespace MagicaCloth2;

public class UnityTimeSpan
{
	private string name; //Field offset: 0x10
	private float stime; //Field offset: 0x18
	private float etime; //Field offset: 0x1C
	private bool isFinish; //Field offset: 0x20

	public UnityTimeSpan(string name) { }

	public void DebugLog() { }

	public void Finish() { }

	public virtual string ToString() { }

	public float TotalMilliSeconds() { }

	public float TotalSeconds() { }

}

