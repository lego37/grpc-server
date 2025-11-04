namespace Uncapped.UI;

public class MasterVolumeSettingModel : OptionSettingRangeModel, IInjectMenuDependencies
{
	[SerializeField]
	private float _volumeDecibelMinValue; //Field offset: 0x30
	[SerializeField]
	private float _volumeDecibelMaxValue; //Field offset: 0x34
	[SerializeField]
	private float _transferFunctionCurvature; //Field offset: 0x38
	private string _exposedParameter; //Field offset: 0x40
	private IAudioManager _audioManager; //Field offset: 0x48

	private Variable MasterVolume
	{
		private get { } //Length: 33
	}

	public MasterVolumeSettingModel() { }

	public virtual void ApplyChange(float value) { }

	public virtual void CreateModel() { }

	private Variable get_MasterVolume() { }

	public override void Inject(IMenuDependenciesProvider dependencies) { }

	public virtual void ResetSetting() { }

}

