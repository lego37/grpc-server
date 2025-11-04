namespace Doozy.Runtime.Reactor.Reflection.Internal;

public abstract class ReflectedValue
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass40_0
	{
		public Type ofType; //Field offset: 0x10

		public <>c__DisplayClass40_0() { }

		internal bool <FieldInfos>b__0(FieldInfo f) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass41_0
	{
		public Type ofType; //Field offset: 0x10

		public <>c__DisplayClass41_0() { }

		internal bool <PropertyInfos>b__0(PropertyInfo p) { }

	}

	internal struct SearchItem
	{
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9; //Field offset: 0x0
			public static Func<FieldInfo, String> <>9__16_0; //Field offset: 0x8
			public static Func<PropertyInfo, String> <>9__16_1; //Field offset: 0x10

			private static <>c() { }

			public <>c() { }

			internal string <.ctor>b__16_0(FieldInfo f) { }

			internal string <.ctor>b__16_1(PropertyInfo p) { }

		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass15_0
		{
			public SearchItem tmpThis; //Field offset: 0x10
			public string f; //Field offset: 0x40

			public <>c__DisplayClass15_0() { }

			internal void <GetSearchActions>b__0() { }

		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass15_1
		{
			public SearchItem tmpThis; //Field offset: 0x10
			public string p; //Field offset: 0x40

			public <>c__DisplayClass15_1() { }

			internal void <GetSearchActions>b__1() { }

		}

		[CompilerGenerated]
		private readonly object <target>k__BackingField; //Field offset: 0x0
		[CompilerGenerated]
		private readonly List<String> <fields>k__BackingField; //Field offset: 0x8
		[CompilerGenerated]
		private readonly List<String> <properties>k__BackingField; //Field offset: 0x10
		public UnityAction<Object> TargetSetter; //Field offset: 0x18
		public UnityAction<String> FieldSetter; //Field offset: 0x20
		public UnityAction<String> PropertySetter; //Field offset: 0x28

		public List<String> fields
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 5
		}

		public List<String> properties
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 5
		}

		public object target
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 4
		}

		private string typeName
		{
			private get { } //Length: 61
		}

		public SearchItem(object target, IEnumerable<FieldInfo> fields, IEnumerable<PropertyInfo> properties, UnityAction<Object> targetSetter, UnityAction<String> fieldSetter, UnityAction<String> propertySetter) { }

		[CompilerGenerated]
		[IsReadOnly]
		public List<String> get_fields() { }

		[CompilerGenerated]
		[IsReadOnly]
		public List<String> get_properties() { }

		[CompilerGenerated]
		[IsReadOnly]
		public object get_target() { }

		private string get_typeName() { }

		private string GetPath(string s) { }

		public List<KeyValuePair`2<String, UnityAction>> GetSearchActions() { }

	}

	[SerializeField]
	protected object Target; //Field offset: 0x10
	[SerializeField]
	protected string FieldName; //Field offset: 0x18
	[SerializeField]
	protected string PropertyName; //Field offset: 0x20
	[SerializeField]
	protected ValueDetails ValueDetails; //Field offset: 0x28
	[CompilerGenerated]
	private FieldInfo <targetField>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private PropertyInfo <targetProperty>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private bool <initialized>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private HashSet<SearchItem> <searchItems>k__BackingField; //Field offset: 0x48

	public string fieldName
	{
		 get { } //Length: 5
	}

	protected bool initialized
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public string propertyName
	{
		 get { } //Length: 5
	}

	protected HashSet<SearchItem> searchItems
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 82
	}

	public object target
	{
		 get { } //Length: 5
	}

	protected FieldInfo targetField
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 82
	}

	protected PropertyInfo targetProperty
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 82
	}

	public ValueDetails valueDetails
	{
		 get { } //Length: 4
	}

	protected ReflectedValue() { }

	protected void ClearValueDetails() { }

	protected static IEnumerable<FieldInfo> FieldInfos(IReflect targetType, Type ofType) { }

	public string get_fieldName() { }

	[CompilerGenerated]
	protected bool get_initialized() { }

	public string get_propertyName() { }

	[CompilerGenerated]
	protected HashSet<SearchItem> get_searchItems() { }

	public object get_target() { }

	[CompilerGenerated]
	protected FieldInfo get_targetField() { }

	[CompilerGenerated]
	protected PropertyInfo get_targetProperty() { }

	public ValueDetails get_valueDetails() { }

	protected IEnumerable<FieldInfo> GetFieldInfos(object targetObject) { }

	protected IEnumerable<FieldInfo> GetFieldInfos(IReflect targetType) { }

	protected GameObject GetGameObject() { }

	protected IEnumerable<PropertyInfo> GetPropertyInfos(object targetObject) { }

	protected IEnumerable<PropertyInfo> GetPropertyInfos(IReflect targetType) { }

	public abstract List<KeyValuePair`2<String, UnityAction>> GetSearchMenuItems() { }

	public abstract bool Initialize() { }

	public abstract bool IsValid() { }

	protected static IEnumerable<PropertyInfo> PropertyInfos(IReflect targetType, Type ofType) { }

	[CompilerGenerated]
	protected void set_initialized(bool value) { }

	[CompilerGenerated]
	protected void set_searchItems(HashSet<SearchItem> value) { }

	[CompilerGenerated]
	protected void set_targetField(FieldInfo value) { }

	[CompilerGenerated]
	protected void set_targetProperty(PropertyInfo value) { }

	protected void SetField(string nameOfField) { }

	protected void SetProperty(string nameOfProperty) { }

	protected void SetTarget(object targetObject) { }

}

