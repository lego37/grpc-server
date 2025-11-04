namespace UnityEngine.Localization;

public abstract class LocalizedReference : ISerializationCallbackReceiver
{
	[SerializeField]
	private TableReference m_TableReference; //Field offset: 0x10
	[SerializeField]
	private TableEntryReference m_TableEntryReference; //Field offset: 0x30
	[SerializeField]
	private FallbackBehavior m_FallbackState; //Field offset: 0x48
	[SerializeField]
	private bool m_WaitForCompletion; //Field offset: 0x4C
	internal Locale m_LocaleOverride; //Field offset: 0x50

	public FallbackBehavior FallbackState
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	internal abstract bool ForceSynchronous
	{
		internal get { } //Length: 0
	}

	public bool IsEmpty
	{
		 get { } //Length: 118
	}

	public Locale LocaleOverride
	{
		 get { } //Length: 5
		 set { } //Length: 384
	}

	public TableEntryReference TableEntryReference
	{
		 get { } //Length: 21
		 set { } //Length: 271
	}

	public TableReference TableReference
	{
		 get { } //Length: 19
		 set { } //Length: 244
	}

	public override bool WaitForCompletion
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	protected LocalizedReference() { }

	protected private abstract void ForceUpdate() { }

	public FallbackBehavior get_FallbackState() { }

	internal abstract bool get_ForceSynchronous() { }

	public bool get_IsEmpty() { }

	public Locale get_LocaleOverride() { }

	public TableEntryReference get_TableEntryReference() { }

	public TableReference get_TableReference() { }

	public override bool get_WaitForCompletion() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	protected abstract void Reset() { }

	public void set_FallbackState(FallbackBehavior value) { }

	public void set_LocaleOverride(Locale value) { }

	public void set_TableEntryReference(TableEntryReference value) { }

	public void set_TableReference(TableReference value) { }

	public override void set_WaitForCompletion(bool value) { }

	public void SetReference(TableReference table, TableEntryReference entry) { }

	public virtual string ToString() { }

}

