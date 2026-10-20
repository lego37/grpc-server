namespace Uncapped.UI;

public abstract class ViewModel : ViewModel, IModelObserver
{
	[CompilerGenerated]
	private bool <IsModelSet>k__BackingField; //Field offset: 0x0

	public private bool IsModelSet
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public T Model
	{
		 get { } //Length: 149
		 set { } //Length: 35
	}

	protected virtual bool UpdateBindingsPostInitialize
	{
		 get { } //Length: 3
	}

	protected ViewModel`1() { }

	protected void AssignModelToOptionalVM(ViewModel<T> optionalVM, T model) { }

	public void ClearModel() { }

	[CompilerGenerated]
	public bool get_IsModelSet() { }

	public T get_Model() { }

	protected virtual bool get_UpdateBindingsPostInitialize() { }

	protected virtual void ModelUpdated(object newModel) { }

	private void ObserveModel(object newModel) { }

	private void OnModelSourceChanged(object previousModel) { }

	protected override void OnModelSourceChanged() { }

	protected abstract void RefreshViewModel() { }

	public virtual void Release() { }

	[CompilerGenerated]
	private void set_IsModelSet(bool value) { }

	public void set_Model(T value) { }

	private override void Uncapped.UI.IModelObserver.OnModelChanged() { }

	private void UnobserveModel(object previousModel) { }

}

