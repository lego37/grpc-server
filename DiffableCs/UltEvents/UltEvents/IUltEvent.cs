namespace UltEvents;

public interface IUltEvent : IUltEventBase
{

	public event Action DynamicCalls
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	[CompilerGenerated]
	public void add_DynamicCalls(Action value) { }

	[CompilerGenerated]
	public void remove_DynamicCalls(Action value) { }

}

