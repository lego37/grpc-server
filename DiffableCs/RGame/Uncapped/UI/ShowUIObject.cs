namespace Uncapped.UI;

public class ShowUIObject
{
	[SerializeField]
	private IntKey<UIPrefabType> _prefabKey; //Field offset: 0x10
	[SerializeReference]
	private ISerializableModel _model; //Field offset: 0x18
	[HideInScriptableObject]
	[SerializeField]
	[Tooltip("Check this when you want to provide a specific transform to parent the instantiated prefab to in the Parent field instead of a predefined CanvasLayer")]
	private bool _overrideCanvasLayer; //Field offset: 0x20
	[SerializeField]
	private CanvasType _canvasLayer; //Field offset: 0x24
	[SerializeField]
	private Transform _parent; //Field offset: 0x28

	public ISerializableModel Model
	{
		 get { } //Length: 5
	}

	public IntKey<UIPrefabType> PrefabKey
	{
		 get { } //Length: 112
	}

	public ShowUIObject() { }

	public ISerializableModel get_Model() { }

	public IntKey<UIPrefabType> get_PrefabKey() { }

	public UIObject Show(IUIObjectPool pool) { }

}

