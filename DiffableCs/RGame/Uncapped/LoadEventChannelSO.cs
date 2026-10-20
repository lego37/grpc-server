namespace Uncapped;

[CreateAssetMenu(menuName = "Events/Load Event Channel")]
public class LoadEventChannelSO : DescriptionBaseSO
{
	internal sealed class LoadEvent : MulticastDelegate
	{

		public LoadEvent(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(GameSceneSO gs, AsyncCallback callback, object object) { }

		public override AsyncOperationHandle<SceneInstance> EndInvoke(IAsyncResult result) { }

		public override AsyncOperationHandle<SceneInstance> Invoke(GameSceneSO gs) { }

	}

	public LoadEvent OnLoadingRequested; //Field offset: 0x28

	public LoadEventChannelSO() { }

	public AsyncOperationHandle<SceneInstance> RaiseEvent(GameSceneSO locationToLoad) { }

}

