namespace Uncapped;

[CreateAssetMenu(menuName = "Events/Unload Event Channel")]
public class UnloadEventChannelSO : DescriptionBaseSO
{
	internal sealed class UnloadEvent : MulticastDelegate
	{

		public UnloadEvent(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(GameSceneSO gs, AsyncCallback callback, object object) { }

		public override AsyncOperationHandle<SceneInstance> EndInvoke(IAsyncResult result) { }

		public override AsyncOperationHandle<SceneInstance> Invoke(GameSceneSO gs) { }

	}

	public UnloadEvent OnUnloadingRequested; //Field offset: 0x28

	public UnloadEventChannelSO() { }

	public AsyncOperationHandle<SceneInstance> RaiseEvent(GameSceneSO locationToUnload) { }

}

