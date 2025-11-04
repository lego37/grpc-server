namespace Uncapped.UI;

public class ProgressBarModel
{
	public float ProgressStartValue; //Field offset: 0x10
	public float ProgressEndValue; //Field offset: 0x14
	public float CurrentValue; //Field offset: 0x18
	public float PreviousValue; //Field offset: 0x1C
	public UnityAction<Single> OnProgressUpdate; //Field offset: 0x20
	public UnityAction OnProgressReachEnd; //Field offset: 0x28
	public UnityAction OnProgressAnimationFinished; //Field offset: 0x30

	public ProgressBarModel() { }

}

