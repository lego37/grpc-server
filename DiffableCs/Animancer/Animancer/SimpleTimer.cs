namespace Animancer;

public struct SimpleTimer : IDisposable
{
	public static readonly Stopwatch Stopwatch; //Field offset: 0x0
	private const string Format = "0.000"; //Field offset: 0x0
	public string name; //Field offset: 0x0
	public double startTime; //Field offset: 0x8
	public double total; //Field offset: 0x10

	public static double CurrentTime
	{
		 get { } //Length: 167
	}

	public bool IsStarted
	{
		 get { } //Length: 22
	}

	private static SimpleTimer() { }

	public SimpleTimer(string name) { }

	public override void Dispose() { }

	public static double get_CurrentTime() { }

	public bool get_IsStarted() { }

	public static SimpleTimer Start(string name = null) { }

	public bool Start() { }

	public bool Stop() { }

	public virtual string ToString() { }

}

