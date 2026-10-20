namespace Doozy.Runtime.Reactor;

public interface IProgressTarget
{

	public void OnProgressUpdate() { }

	public void SetProgressAt(float progress) { }

}

