namespace Uncapped.UI;

public abstract class ViewModel : UIObject, IBindingCollectionSource, ICreateHandler
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass19_0
	{
		public ViewModel <>4__this; //Field offset: 0x10
		public string bindablePropertyName; //Field offset: 0x18

		public <>c__DisplayClass19_0() { }

		internal void <Set>b__0(string _) { }

	}

	private Dictionary<String, ValueTuple`2<LocalizedString, ChangeHandler>> _changeHandlers; //Field offset: 0x38
	[SerializeField]
	protected BindingCollection _bindings; //Field offset: 0x40
	protected object _model; //Field offset: 0x48

	public override BindingCollection Bindings
	{
		 get { } //Length: 5
	}

	public object Model
	{
		 get { } //Length: 5
		 set { } //Length: 17
	}

	protected override bool UpdateBindingsPostInitialize
	{
		 get { } //Length: 3
	}

	protected ViewModel() { }

	public override void Create() { }

	protected bool ForceSet(ref T backingValue, T newValue, string bindablePropertyName = null, String[] alsoUpdate) { }

	public override BindingCollection get_Bindings() { }

	public object get_Model() { }

	protected override bool get_UpdateBindingsPostInitialize() { }

	public virtual void Initialize() { }

	protected void InitializeBindings(bool updateAll) { }

	protected override void ModelUpdated(object newModel) { }

	public virtual void Release() { }

	protected bool Set(ref T backingValue, T newValue, string bindablePropertyName = null, String[] alsoUpdate) { }

	protected bool Set(ref T[] backingValue, T[] newValue, string bindablePropertyName = null, String[] alsoUpdate) { }

	protected bool Set(ref LocalizedString backingValue, LocalizedString newValue, string bindablePropertyName = null, String[] alsoUpdate) { }

	public void set_Model(object value) { }

	internal void UpdateAllBindings() { }

	protected void UpdateBindings(string bindablePropertyName) { }

	protected void UpdateBindings(string bindablePropertyName, String[] alsoUpdate) { }

}

