namespace UnityEngine.Localization.Tables;

public class AssetTableEntry : TableEntry
{
	[CompilerGenerated]
	private AsyncOperationHandle<Object[]> <PreloadAsyncOperation>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private AsyncOperationHandle <AsyncOperation>k__BackingField; //Field offset: 0x48
	private string m_GuidCache; //Field offset: 0x60
	private string m_SubAssetNameCache; //Field offset: 0x68

	public string Address
	{
		 get { } //Length: 27
		 set { } //Length: 275
	}

	internal AsyncOperationHandle AsyncOperation
	{
		[CompilerGenerated]
		internal get { } //Length: 21
		[CompilerGenerated]
		internal set { } //Length: 98
	}

	public string Guid
	{
		 get { } //Length: 276
		 set { } //Length: 275
	}

	public bool IsEmpty
	{
		 get { } //Length: 47
	}

	public bool IsSubAsset
	{
		 get { } //Length: 93
	}

	internal AsyncOperationHandle<Object[]> PreloadAsyncOperation
	{
		[CompilerGenerated]
		internal get { } //Length: 19
		[CompilerGenerated]
		internal set { } //Length: 83
	}

	public string SubAssetName
	{
		 get { } //Length: 292
	}

	internal AssetTableEntry() { }

	public string get_Address() { }

	[CompilerGenerated]
	internal AsyncOperationHandle get_AsyncOperation() { }

	public string get_Guid() { }

	public bool get_IsEmpty() { }

	public bool get_IsSubAsset() { }

	[CompilerGenerated]
	internal AsyncOperationHandle<Object[]> get_PreloadAsyncOperation() { }

	public string get_SubAssetName() { }

	internal Type GetExpectedType() { }

	public void RemoveFromTable() { }

	public void set_Address(string value) { }

	[CompilerGenerated]
	internal void set_AsyncOperation(AsyncOperationHandle value) { }

	public void set_Guid(string value) { }

	[CompilerGenerated]
	internal void set_PreloadAsyncOperation(AsyncOperationHandle<Object[]> value) { }

	public void SetAssetOverride(T asset) { }

}

