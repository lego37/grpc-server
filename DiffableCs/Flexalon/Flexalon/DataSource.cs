namespace Flexalon;

public interface DataSource
{

	public event Action DataChanged
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public IReadOnlyList<Object> Data
	{
		 get { } //Length: 0
	}

	[CompilerGenerated]
	public void add_DataChanged(Action value) { }

	public IReadOnlyList<Object> get_Data() { }

	[CompilerGenerated]
	public void remove_DataChanged(Action value) { }

}

