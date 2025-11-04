namespace Uncapped.UI;

public class FriendModel : IObservableModel
{
	[CompilerGenerated]
	private struct <PostTextureLoadAsync>d__23 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public Task<Nullable`1<Image>> task; //Field offset: 0x28
		public FriendModel <>4__this; //Field offset: 0x30
		private TaskAwaiter<Nullable`1<Image>> <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private Friend _friend; //Field offset: 0x10
	private FriendExtension _friendExtension; //Field offset: 0x18
	private bool _isImageDirty; //Field offset: 0x20
	private Texture2D _image; //Field offset: 0x28
	private Action _modelChanged; //Field offset: 0x30

	public string DisplayName
	{
		 get { } //Length: 119
	}

	public Friend Friend
	{
		 get { } //Length: 5
		 set { } //Length: 52
	}

	public FriendExtension FriendExtension
	{
		 get { } //Length: 5
	}

	public Texture2D Image
	{
		 get { } //Length: 5
		 set { } //Length: 103
	}

	public Action ModelChanged
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	public FriendOnlineStatus OnlineStatus
	{
		 get { } //Length: 585
	}

	public FriendModel(ref Friend friend, bool aliased = false) { }

	public void EnsureSteamAvatarUpdated() { }

	public string get_DisplayName() { }

	public Friend get_Friend() { }

	public FriendExtension get_FriendExtension() { }

	public Texture2D get_Image() { }

	public Action get_ModelChanged() { }

	public FriendOnlineStatus get_OnlineStatus() { }

	public void OnServerStateChanged() { }

	[AsyncStateMachine(typeof(<PostTextureLoadAsync>d__23))]
	private void PostTextureLoadAsync(Task<Nullable`1<Image>> task) { }

	public void set_Friend(Friend value) { }

	public void set_Image(Texture2D value) { }

	public void set_ModelChanged(Action value) { }

	public void SetImageDirty() { }

	private override void Uncapped.UI.IObservableModel.Observe(IModelObserver observer) { }

	private override void Uncapped.UI.IObservableModel.Unobserve(IModelObserver observer) { }

	private void UpdateFriendExtension() { }

}

