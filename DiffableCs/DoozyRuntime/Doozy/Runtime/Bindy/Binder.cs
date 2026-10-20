namespace Doozy.Runtime.Bindy;

[AddComponentMenu(null)]
public class Binder : MonoBehaviour
{
	private Bind m_Bind; //Field offset: 0x20
	[SerializeField]
	private BindId BindId; //Field offset: 0x28
	[SerializeField]
	private List<Bindable> Bindables; //Field offset: 0x30
	private bool m_IsInitialized; //Field offset: 0x38

	public Bind bind
	{
		 get { } //Length: 5
	}

	public List<Bindable> bindables
	{
		 get { } //Length: 5
	}

	public BindId bindId
	{
		 get { } //Length: 5
	}

	public Binder() { }

	private void AddBindablesToBind() { }

	private void Awake() { }

	public Bind get_bind() { }

	public List<Bindable> get_bindables() { }

	public BindId get_bindId() { }

	private void InitializeBindables() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void RemoveBindablesFromBind() { }

}

