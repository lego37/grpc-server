namespace Uncapped;

[CreateAssetMenu(fileName = "AudioMenuOptions", menuName = "Scriptable Objects/Sound/AudioMenuOptions", order = 1)]
public class AudioMenuOptions : ScriptableObject
{
	[SerializeField]
	private float _masterVolumeDecibelMinValue; //Field offset: 0x18
	[SerializeField]
	private float _masterVolumeDecibelMaxValue; //Field offset: 0x1C
	[SerializeField]
	private float _dialogueVolumeDecibelMinValue; //Field offset: 0x20
	[SerializeField]
	private float _dialogueVolumeDecibelMaxValue; //Field offset: 0x24
	[SerializeField]
	private float _sfxVolumeDecibelMinValue; //Field offset: 0x28
	[SerializeField]
	private float _sfxVolumeDecibelMaxValue; //Field offset: 0x2C
	[SerializeField]
	private float _musicVolumeDecibelMinValue; //Field offset: 0x30
	[SerializeField]
	private float _musicVolumeDecibelMaxValue; //Field offset: 0x34
	[SerializeField]
	private float _transferFunctionCurvature; //Field offset: 0x38

	public float DialogueVolumeDecibelMaxValue
	{
		 get { } //Length: 6
	}

	public float DialogueVolumeDecibelMinValue
	{
		 get { } //Length: 6
	}

	public float MasterVolumeDecibelMaxValue
	{
		 get { } //Length: 6
	}

	public float MasterVolumeDecibelMinValue
	{
		 get { } //Length: 6
	}

	public float MusicVolumeDecibelMaxValue
	{
		 get { } //Length: 6
	}

	public float MusicVolumeDecibelMinValue
	{
		 get { } //Length: 6
	}

	public float SFXVolumeDecibelMaxValue
	{
		 get { } //Length: 6
	}

	public float SFXVolumeDecibelMinValue
	{
		 get { } //Length: 6
	}

	public float TransferFunctionCurvature
	{
		 get { } //Length: 6
	}

	public AudioMenuOptions() { }

	public float get_DialogueVolumeDecibelMaxValue() { }

	public float get_DialogueVolumeDecibelMinValue() { }

	public float get_MasterVolumeDecibelMaxValue() { }

	public float get_MasterVolumeDecibelMinValue() { }

	public float get_MusicVolumeDecibelMaxValue() { }

	public float get_MusicVolumeDecibelMinValue() { }

	public float get_SFXVolumeDecibelMaxValue() { }

	public float get_SFXVolumeDecibelMinValue() { }

	public float get_TransferFunctionCurvature() { }

}

