namespace Uncapped;

public class LocalizedSoundCollectionAccess
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass18_0
	{
		public LocalizedSoundCollectionAccess <>4__this; //Field offset: 0x10
		public LoadCompleteHandler onPreloadComplete; //Field offset: 0x18

		public <>c__DisplayClass18_0() { }

		internal void <Preload>b__0(AsyncOperationHandle<SoundCollection> callback) { }

	}

	internal sealed class LoadCompleteHandler : MulticastDelegate
	{

		public LoadCompleteHandler(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(bool success, SoundCollection collection, AsyncCallback callback, object object) { }

		public override void EndInvoke(IAsyncResult result) { }

		public override void Invoke(bool success, SoundCollection collection) { }

	}

	private const string Unset = "<Unset>"; //Field offset: 0x0
	[DoNotSerialize]
	private SoundCollection _soundCollectionCache; //Field offset: 0x10
	[HideInInspector]
	[SerializeField]
	private LocalizedSoundCollection _localizedSoundCollection; //Field offset: 0x18
	private List<ValueDropdownItem> _tableOptions; //Field offset: 0x20
	private List<ValueDropdownItem> _tableEntryOptions; //Field offset: 0x28
	public AudioLocTable Table; //Field offset: 0x30
	public string RowKey; //Field offset: 0x38

	public bool HasBeenPreloaded
	{
		 get { } //Length: 202
	}

	public bool IsEmpty
	{
		 get { } //Length: 9
	}

	public LocalizedSoundCollection LocalizedSoundCollection
	{
		 get { } //Length: 5
	}

	public SoundCollection SoundCollectionCache
	{
		 get { } //Length: 5
	}

	public LocalizedSoundCollectionAccess() { }

	public void ClearCachedCollection() { }

	public bool get_HasBeenPreloaded() { }

	public bool get_IsEmpty() { }

	public LocalizedSoundCollection get_LocalizedSoundCollection() { }

	public SoundCollection get_SoundCollectionCache() { }

	public string GetDebugName() { }

	public void Preload(LoadCompleteHandler onPreloadComplete = null) { }

	private bool RegenerateLocalizedSoundCollection() { }

}

