namespace Uncapped.UI.Doozy.Runtime.Bindy;

public class BindingCollection : IEnumerable<Binding>, IEnumerable
{
	private bool _initialized; //Field offset: 0x10
	[SerializeField]
	private List<Binding> _bindings; //Field offset: 0x18

	public bool Initialized
	{
		 get { } //Length: 5
	}

	public BindingCollection() { }

	public void Create() { }

	public Bindable FindSourceBindable(string variableName, VariableType variableType = 2) { }

	public Binding FindSourceBinding(string variableName, object variableTarget, VariableType variableType = 2) { }

	public bool get_Initialized() { }

	public override IEnumerator<Binding> GetEnumerator() { }

	public List<Binding> GetMutableBindingList() { }

	public void Initialize() { }

	public void InjectContext(GameObject dataContext) { }

	[Conditional("UNITY_EDITOR")]
	private void Preview(GameObject context, Action updateAction) { }

	public void Release() { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public void Update(GameObject context, string variableName) { }

	private void Update_Impl(string variableName) { }

	public void UpdateAll(GameObject context) { }

	private void UpdateAll_Impl() { }

}

