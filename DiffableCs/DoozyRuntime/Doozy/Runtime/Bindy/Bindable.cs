namespace Doozy.Runtime.Bindy;

public class Bindable : IBindable
{
	[CompilerGenerated]
	private GameObject <gameObject>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Guid <guid>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private Bind <bind>k__BackingField; //Field offset: 0x28
	[SerializeField]
	protected ConnectionType ConnectionType; //Field offset: 0x30
	[SerializeField]
	protected BindyValue BindyValue; //Field offset: 0x38
	[SerializeField]
	protected ValueTransformer Transformer; //Field offset: 0x40
	[CompilerGenerated]
	private UnityAction <onValueChanged>k__BackingField; //Field offset: 0x48

	public private override Bind bind
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public BindyValue bindyValue
	{
		 get { } //Length: 5
	}

	public ConnectionType connectionType
	{
		 get { } //Length: 4
	}

	public GameObject gameObject
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 82
	}

	public override Guid guid
	{
		[CompilerGenerated]
		 get { } //Length: 11
	}

	public bool hasTransformer
	{
		 get { } //Length: 202
	}

	public UnityAction onValueChanged
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 82
	}

	public ValueTransformer transformer
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	public object value
	{
		 get { } //Length: 79
		 set { } //Length: 100
	}

	public Type valueType
	{
		 get { } //Length: 200
	}

	public Bindable(BindyValue bindyValue) { }

	public Bindable() { }

	public Bindable BindTo(Bind targetBind) { }

	[CompilerGenerated]
	public override Bind get_bind() { }

	public BindyValue get_bindyValue() { }

	public ConnectionType get_connectionType() { }

	[CompilerGenerated]
	public GameObject get_gameObject() { }

	[CompilerGenerated]
	public override Guid get_guid() { }

	public bool get_hasTransformer() { }

	[CompilerGenerated]
	public UnityAction get_onValueChanged() { }

	public ValueTransformer get_transformer() { }

	public object get_value() { }

	public Type get_valueType() { }

	public override object GetValue() { }

	public bool Initialize() { }

	protected void NotifyBind() { }

	public static void ProcessValue(Bind bind, Bindable sourceBindable, Bindable targetBindable) { }

	[CompilerGenerated]
	protected private void set_bind(Bind value) { }

	[CompilerGenerated]
	public void set_gameObject(GameObject value) { }

	[CompilerGenerated]
	public void set_onValueChanged(UnityAction value) { }

	public void set_transformer(ValueTransformer value) { }

	public void set_value(object value) { }

	public Bindable SetConnectionType(ConnectionType connection) { }

	public Bindable SetTargetField(object targetObject, string targetFieldName) { }

	public Bindable SetTargetProperty(object targetObject, string targetPropertyName) { }

	public override void SetValue(object newValue) { }

	public override void SetValueWithoutNotify(object newValue) { }

	public virtual string ToString() { }

	public Bindable UnbindFrom(Bind targetBind) { }

}

