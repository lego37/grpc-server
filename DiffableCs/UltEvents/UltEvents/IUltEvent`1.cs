namespace UltEvents;

public interface IUltEvent : IUltEventBase
{

	public event Action<T0> DynamicCalls
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	[CompilerGenerated]
	public void add_DynamicCalls(Action<T0> value) { }

	[CompilerGenerated]
	public void remove_DynamicCalls(Action<T0> value) { }

}

