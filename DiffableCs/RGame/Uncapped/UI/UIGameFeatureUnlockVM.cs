namespace Uncapped.UI;

public class UIGameFeatureUnlockVM : ViewModel<UIGameFeatureUnlockModel>
{
	private FeatureUnlockBit _feature; //Field offset: 0x58

	public private FeatureUnlockBit Feature
	{
		 get { } //Length: 4
		private set { } //Length: 144
	}

	public UIGameFeatureUnlockVM() { }

	public FeatureUnlockBit get_Feature() { }

	protected virtual void RefreshViewModel() { }

	private void set_Feature(FeatureUnlockBit value) { }

}

