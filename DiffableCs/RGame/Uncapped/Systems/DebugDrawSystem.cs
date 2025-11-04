namespace Uncapped.Systems;

public class DebugDrawSystem : IGameplaySystem, IJobUpdate
{
	private PopupTextData _popupTextData; //Field offset: 0x10

	private override int Uncapped.Systems.IJobUpdate.MaxSteps
	{
		private get { } //Length: 6
	}

	public DebugDrawSystem(IGameDependenciesProvider deps) { }

	[Conditional("UNITY_EDITOR")]
	[Conditional("DEVELOPMENT_BUILD")]
	private void DebugDrawPopupText() { }

	public void Dispose() { }

	public void RequestPopupText(DebugDrawPopupTextSignal signal) { }

	private override void Uncapped.Systems.IGameplaySystem.Reset(ResetMode resetMode) { }

	private override int Uncapped.Systems.IJobUpdate.get_MaxSteps() { }

	private override void Uncapped.Systems.IJobUpdate.UpdateSteps(int step, int lastStep) { }

}

