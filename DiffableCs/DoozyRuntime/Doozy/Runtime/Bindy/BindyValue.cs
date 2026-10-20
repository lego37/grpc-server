namespace Doozy.Runtime.Bindy;

public class BindyValue
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Object> <>9__46_0; //Field offset: 0x8
		public static Action<Object> <>9__46_1; //Field offset: 0x10
		public static UnityAction <>9__46_2; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal object <.ctor>b__46_0() { }

		internal void <.ctor>b__46_1(object _) { }

		internal void <.ctor>b__46_2() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass49_0
	{
		public GameObject gameObj; //Field offset: 0x10

		public <>c__DisplayClass49_0() { }

		internal object <Initialize>b__2() { }

		internal void <Initialize>b__3(object val) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass64_0
	{
		public Type ofType; //Field offset: 0x10

		public <>c__DisplayClass64_0() { }

		internal bool <FieldInfos>b__0(FieldInfo f) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass65_0
	{
		public Type ofType; //Field offset: 0x10

		public <>c__DisplayClass65_0() { }

		internal bool <PropertyInfos>b__0(PropertyInfo p) { }

	}

	[CompilerGenerated]
	private UnityAction <onValueChanged>k__BackingField; //Field offset: 0x10
	[SerializeField]
	protected private object Target; //Field offset: 0x18
	[SerializeField]
	protected private string VariableName; //Field offset: 0x20
	[SerializeField]
	protected private VariableType VariableType; //Field offset: 0x28
	[CompilerGenerated]
	private FieldInfo <targetField>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private PropertyInfo <targetProperty>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private Func<Object> <getter>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private Action<Object> <setter>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private bool <initialized>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private int <lastFrameValueWasChanged>k__BackingField; //Field offset: 0x54
	[CompilerGenerated]
	private object <previousValue>k__BackingField; //Field offset: 0x58

	private Func<Object> getter
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	protected bool initialized
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	private int lastFrameValueWasChanged
	{
		[CompilerGenerated]
		private get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public UnityAction onValueChanged
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 82
	}

	private object previousValue
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	private Action<Object> setter
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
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

	public object value
	{
		 get { } //Length: 65
		 set { } //Length: 8
	}

	public Type valueType
	{
		 get { } //Length: 191
	}

	public string variableName
	{
		 get { } //Length: 5
	}

	public VariableType variableType
	{
		 get { } //Length: 4
	}

	public BindyValue() { }

	[CompilerGenerated]
	private object <Initialize>b__49_0() { }

	[CompilerGenerated]
	private void <Initialize>b__49_1(object val) { }

	[CompilerGenerated]
	private object <Initialize>b__49_4() { }

	[CompilerGenerated]
	private void <Initialize>b__49_5(object val) { }

	[CompilerGenerated]
	private bool <IsValid>b__51_0(PropertyInfo p) { }

	[CompilerGenerated]
	private bool <IsValid>b__51_1(FieldInfo f) { }

	public static FieldInfo[] CachedFieldInfos(IReflect targetType, Type ofType = null) { }

	public static PropertyInfo[] CachedPropertyInfos(IReflect targetType, Type ofType = null) { }

	public BindyValue ClearValueDetails() { }

	public static IEnumerable<FieldInfo> FieldInfos(IReflect targetType, Type ofType = null) { }

	[CompilerGenerated]
	private Func<Object> get_getter() { }

	[CompilerGenerated]
	protected bool get_initialized() { }

	[CompilerGenerated]
	private int get_lastFrameValueWasChanged() { }

	[CompilerGenerated]
	public UnityAction get_onValueChanged() { }

	[CompilerGenerated]
	private object get_previousValue() { }

	[CompilerGenerated]
	private Action<Object> get_setter() { }

	public object get_target() { }

	[CompilerGenerated]
	protected FieldInfo get_targetField() { }

	[CompilerGenerated]
	protected PropertyInfo get_targetProperty() { }

	public object get_value() { }

	public Type get_valueType() { }

	public string get_variableName() { }

	public VariableType get_variableType() { }

	public static IEnumerable<FieldInfo> GetCachedFieldInfos(IReflect targetType, Type fieldType = null) { }

	public static IEnumerable<PropertyInfo> GetCachedPropertyInfos(IReflect targetType, Type propertyType = null) { }

	public static IEnumerable<FieldInfo> GetFieldInfos(object targetObject, Type fieldType = null) { }

	public GameObject GetGameObject() { }

	public static IEnumerable<PropertyInfo> GetPropertyInfos(object targetObject, Type propertyType = null) { }

	public object GetValue() { }

	public bool HasValueChanged() { }

	public bool Initialize() { }

	public bool IsValid() { }

	public static IEnumerable<PropertyInfo> PropertyInfos(IReflect targetType, Type ofType = null) { }

	[CompilerGenerated]
	private void set_getter(Func<Object> value) { }

	[CompilerGenerated]
	protected void set_initialized(bool value) { }

	[CompilerGenerated]
	private void set_lastFrameValueWasChanged(int value) { }

	[CompilerGenerated]
	public void set_onValueChanged(UnityAction value) { }

	[CompilerGenerated]
	private void set_previousValue(object value) { }

	[CompilerGenerated]
	private void set_setter(Action<Object> value) { }

	[CompilerGenerated]
	protected void set_targetField(FieldInfo value) { }

	[CompilerGenerated]
	protected void set_targetProperty(PropertyInfo value) { }

	public void set_value(object value) { }

	public BindyValue SetField(string nameOfField) { }

	public BindyValue SetProperty(string nameOfProperty) { }

	public BindyValue SetTarget(object targetObject) { }

	public void SetValue(object newValue) { }

	public virtual string ToString() { }

}

