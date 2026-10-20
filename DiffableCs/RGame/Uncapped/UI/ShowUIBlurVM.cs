namespace Uncapped.UI;

public class ShowUIBlurVM : ViewModel<ShowUIBlurModel>, ISerializableModelReceiver
{
	private bool _shouldBlur; //Field offset: 0x58

	public private bool ShouldBlur
	{
		 get { } //Length: 5
		private set { } //Length: 146
	}

	public ShowUIBlurVM() { }

	public bool get_ShouldBlur() { }

	protected virtual void RefreshViewModel() { }

	private void set_ShouldBlur(bool value) { }

	private override void Uncapped.UI.ISerializableModelReceiver.UpdateModel(ISerializableModel iModel) { }

}

