namespace Doozy.Runtime.Reactor;

public abstract class ProgressTarget : MonoBehaviour
{
	internal enum Mode
	{
		Progress = 0,
		Value = 1,
	}

	[SerializeField]
	private Mode TargetMode; //Field offset: 0x20

	public Mode targetMode
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	protected ProgressTarget() { }

	public Mode get_targetMode() { }

	public void set_targetMode(Mode value) { }

	public abstract void UpdateTarget(Progressor progressor) { }

	public abstract void UpdateTarget(ProgressorGroup progressorGroup) { }

}

