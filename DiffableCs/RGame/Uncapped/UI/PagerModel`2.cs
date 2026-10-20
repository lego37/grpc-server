namespace Uncapped.UI;

public abstract class PagerModel : IObservableModel
{
	[CompilerGenerated]
	private readonly UIElementContainer<VMT> <Container>k__BackingField; //Field offset: 0x0
	private List<ModelT> _elements; //Field offset: 0x0
	private Action _modelChanged; //Field offset: 0x0

	public UIElementContainer<VMT> Container
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public List<ModelT> Elements
	{
		 get { } //Length: 5
		 set { } //Length: 103
	}

	protected PagerModel`2(UIElementContainer<VMT> container, List<ModelT> elements) { }

	[CompilerGenerated]
	public UIElementContainer<VMT> get_Container() { }

	public List<ModelT> get_Elements() { }

	public override void Observe(IModelObserver observer) { }

	public void set_Elements(List<ModelT> value) { }

	public override void Unobserve(IModelObserver observer) { }

}

