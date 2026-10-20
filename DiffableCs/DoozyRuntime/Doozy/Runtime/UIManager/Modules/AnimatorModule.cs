namespace Doozy.Runtime.UIManager.Modules;

[AddComponentMenu("Mody/Animator Module")]
public class AnimatorModule : ModyModule
{
	public const string k_DefaultModuleName = "Animator"; //Field offset: 0x0
	public List<ReactorAnimator> Animators; //Field offset: 0x38
	public SimpleModyAction PlayForward; //Field offset: 0x40
	public SimpleModyAction PlayReverse; //Field offset: 0x48
	public SimpleModyAction Stop; //Field offset: 0x50
	public SimpleModyAction Finish; //Field offset: 0x58
	public SimpleModyAction Reverse; //Field offset: 0x60
	public SimpleModyAction Rewind; //Field offset: 0x68
	public SimpleModyAction Pause; //Field offset: 0x70
	public SimpleModyAction Resume; //Field offset: 0x78
	public FloatModyAction SetProgressAt; //Field offset: 0x80
	public SimpleModyAction SetProgressAtZero; //Field offset: 0x88
	public SimpleModyAction SetProgressAtOne; //Field offset: 0x90
	public FloatModyAction PlayToProgress; //Field offset: 0x98
	public FloatModyAction PlayFromProgress; //Field offset: 0xA0
	public SimpleModyAction UpdateValues; //Field offset: 0xA8

	public AnimatorModule() { }

	public AnimatorModule(string moduleName) { }

	public void CleanAnimatorsList() { }

	public void ExecuteFinish() { }

	public void ExecutePause() { }

	public void ExecutePlayForward() { }

	public void ExecutePlayFromProgress(float value) { }

	public void ExecutePlayReverse() { }

	public void ExecutePlayToProgress(float value) { }

	public void ExecuteResume() { }

	public void ExecuteReverse() { }

	public void ExecuteRewind() { }

	public void ExecuteSetProgressAt(float value) { }

	public void ExecuteSetProgressAtOne() { }

	public void ExecuteSetProgressAtZero() { }

	public void ExecuteStop() { }

	public void ExecuteUpdateValues() { }

	protected virtual void SetupActions() { }

}

