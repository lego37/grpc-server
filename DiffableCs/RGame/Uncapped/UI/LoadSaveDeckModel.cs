namespace Uncapped.UI;

public class LoadSaveDeckModel : IObservableModel, ISerializableModel
{
	[CompilerGenerated]
	[SerializeField]
	private ModeType <ModeType>k__BackingField; //Field offset: 0x10
	private int _selectedDeckIndex; //Field offset: 0x14
	private Action _onDeckIndexChanged; //Field offset: 0x18

	public private ModeType ModeType
	{
		[CompilerGenerated]
		 get { } //Length: 112
		[CompilerGenerated]
		private set { } //Length: 876
	}

	public int SelectedDeckIndex
	{
		 get { } //Length: 4
		 set { } //Length: 237
	}

	public LoadSaveDeckModel(ModeType modeType) { }

	[CompilerGenerated]
	public ModeType get_ModeType() { }

	public int get_SelectedDeckIndex() { }

	[CompilerGenerated]
	private void set_ModeType(ModeType value) { }

	public void set_SelectedDeckIndex(int value) { }

	private override void Uncapped.UI.IObservableModel.Observe(IModelObserver observer) { }

	private override void Uncapped.UI.IObservableModel.Unobserve(IModelObserver observer) { }

}

