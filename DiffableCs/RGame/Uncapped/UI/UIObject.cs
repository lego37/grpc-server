namespace Uncapped.UI;

public class UIObject : MonoBehaviour, IInjectUILifecycleOwner, IDestroyHandler, IInitializeHandler, IReleaseHandler
{
	protected bool _isInitialized; //Field offset: 0x20
	[CompilerGenerated]
	private UILifecycleOwner <Owner>k__BackingField; //Field offset: 0x28
	private RectTransform _rectTransform; //Field offset: 0x30

	public bool IsInitialized
	{
		 get { } //Length: 5
	}

	public private UILifecycleOwner Owner
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public RectTransform RectTransform
	{
		 get { } //Length: 325
	}

	public UIObject() { }

	public override void Destroy() { }

	public bool get_IsInitialized() { }

	[CompilerGenerated]
	public UILifecycleOwner get_Owner() { }

	public RectTransform get_RectTransform() { }

	public override void Initialize() { }

	public override void Inject(UILifecycleOwner owner) { }

	public override void Release() { }

	[CompilerGenerated]
	private void set_Owner(UILifecycleOwner value) { }

}

