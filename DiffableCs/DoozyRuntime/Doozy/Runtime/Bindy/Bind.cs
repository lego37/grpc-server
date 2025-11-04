namespace Doozy.Runtime.Bindy;

public class Bind
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass28_0
	{
		public Guid changedBindableGuid; //Field offset: 0x10

		public <>c__DisplayClass28_0() { }

		internal bool <NotifyChange>b__0(Bindable b) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass34_0
	{
		public Guid bindableGuid; //Field offset: 0x10

		public <>c__DisplayClass34_0() { }

		internal bool <RemoveBindable>b__0(Bindable b) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass39_0
	{
		public Guid guid; //Field offset: 0x10

		public <>c__DisplayClass39_0() { }

		internal bool <ContainsBind>b__0(Bind bind) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass41_0
	{
		public BindId id; //Field offset: 0x10

		public <>c__DisplayClass41_0() { }

		internal bool <ContainsBind>b__0(Bind bind) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass44_0
	{
		public BindId id; //Field offset: 0x10
		public Func<Bind, Boolean> <>9__0; //Field offset: 0x18

		public <>c__DisplayClass44_0() { }

		internal bool <GetBind>b__0(Bind bind) { }

	}

	[CompilerGenerated]
	private static HashSet<Bind> <binds>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly BindId <id>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Guid <guid>k__BackingField; //Field offset: 0x18
	private HashSet<Bindable> m_Bindables; //Field offset: 0x28
	private HashSet<Guid> m_BindableGuids; //Field offset: 0x30
	[CompilerGenerated]
	private Bindable <lastBindable>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private object <lastValue>k__BackingField; //Field offset: 0x40

	private HashSet<Guid> bindableGuids
	{
		private get { } //Length: 176
	}

	private HashSet<Bindable> bindables
	{
		private get { } //Length: 191
	}

	private static HashSet<Bind> binds
	{
		[CompilerGenerated]
		private get { } //Length: 83
		[CompilerGenerated]
		private set { } //Length: 167
	}

	public Guid guid
	{
		[CompilerGenerated]
		 get { } //Length: 11
	}

	public BindId id
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public private Bindable lastBindable
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private object lastValue
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	private static Bind() { }

	public Bind(BindId id) { }

	public Bind(string category, string name) { }

	public Bind() { }

	public static ValueTuple<Boolean, String> AddBind(Bind bind) { }

	public Bind AddBindable(Bindable bindable) { }

	public Bind AddBindables(Bindable[] bindablesToAdd) { }

	public Bind AddBindables(Bindable bindableA, Bindable bindableB) { }

	public Bind AddBindables(Bindable[] bindablesToAdd) { }

	public static bool ContainsBind(string category, string name) { }

	public static bool ContainsBind(BindId id) { }

	public static bool ContainsBind(string guid) { }

	public static bool ContainsBind(Guid guid) { }

	private HashSet<Guid> get_bindableGuids() { }

	private HashSet<Bindable> get_bindables() { }

	[CompilerGenerated]
	private static HashSet<Bind> get_binds() { }

	[CompilerGenerated]
	public Guid get_guid() { }

	[CompilerGenerated]
	public BindId get_id() { }

	[CompilerGenerated]
	public Bindable get_lastBindable() { }

	[CompilerGenerated]
	public object get_lastValue() { }

	public static Bind GetBind(string category, string name) { }

	public static Bind GetBind(BindId id) { }

	public static Bind GetBind() { }

	public void NotifyChange(Guid changedBindableGuid) { }

	[ExecuteOnReload]
	private void OnReload() { }

	public static ValueTuple<Boolean, String> RemoveBind(Bind bind) { }

	public Bind RemoveBindable(Guid bindableGuid) { }

	public Bind RemoveBindable(Bindable bindable) { }

	public Bind RemoveBindable(string bindableGuid) { }

	public Bind RemoveBindables(Guid[] bindableGuidsToRemove) { }

	public Bind RemoveBindables(Bindable[] bindablesToRemove) { }

	public Bind RemoveBindables(String[] bindableGuidsToRemove) { }

	[CompilerGenerated]
	private static void set_binds(HashSet<Bind> value) { }

	[CompilerGenerated]
	private void set_lastBindable(Bindable value) { }

	[CompilerGenerated]
	private void set_lastValue(object value) { }

}

