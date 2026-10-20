namespace Uncapped;

public interface IGraphicSettingsObserver
{

	public event Action<Tuple`2<Int32, Int32>> ResolutionChanged
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event Action<Int32> ScreenPercentageChanged
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	[CompilerGenerated]
	public void add_ResolutionChanged(Action<Tuple`2<Int32, Int32>> value) { }

	[CompilerGenerated]
	public void add_ScreenPercentageChanged(Action<Int32> value) { }

	[CompilerGenerated]
	public void remove_ResolutionChanged(Action<Tuple`2<Int32, Int32>> value) { }

	[CompilerGenerated]
	public void remove_ScreenPercentageChanged(Action<Int32> value) { }

}

