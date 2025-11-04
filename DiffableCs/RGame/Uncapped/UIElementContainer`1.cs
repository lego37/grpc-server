namespace Uncapped;

public abstract class UIElementContainer
{
	[SerializeField]
	private bool _overrideMaxElements; //Field offset: 0x0
	[SerializeField]
	private int _maxElements; //Field offset: 0x0
	public RectTransform Root; //Field offset: 0x0
	public IntKey<UIPrefabType> PrefabType; //Field offset: 0x0

	private string IncompatibleTypeMessage
	{
		private get { } //Length: 349
	}

	protected UIElementContainer`1() { }

	private int CalculateMaxElements() { }

	private string get_IncompatibleTypeMessage() { }

	public int GetMaxElements() { }

	public T Take(IUIObjectPool pool) { }

}

