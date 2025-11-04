namespace Animancer;

public class LazyStack
{
	private readonly List<T> Stack; //Field offset: 0x0
	private int _CurrentIndex; //Field offset: 0x0
	[CompilerGenerated]
	private T <Current>k__BackingField; //Field offset: 0x0

	public private T Current
	{
		[CompilerGenerated]
		 get { } //Length: 161
		[CompilerGenerated]
		private set { } //Length: 185
	}

	public LazyStack`1() { }

	public LazyStack`1(int capacity) { }

	public void Decrement() { }

	[CompilerGenerated]
	public T get_Current() { }

	public T Increment() { }

	[CompilerGenerated]
	private void set_Current(T value) { }

}

