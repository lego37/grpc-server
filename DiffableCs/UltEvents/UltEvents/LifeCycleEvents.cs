namespace UltEvents;

[AddComponentMenu("UltEvents/Life Cycle Events")]
[DisallowMultipleComponent]
[HelpURL("https://kybernetik.com.au/ultevents/api/UltEvents/LifeCycleEvents")]
public class LifeCycleEvents : MonoBehaviour
{
	[SerializeField]
	private UltEvent _AwakeEvent; //Field offset: 0x20
	[SerializeField]
	private UltEvent _StartEvent; //Field offset: 0x28
	[SerializeField]
	private UltEvent _EnableEvent; //Field offset: 0x30
	[SerializeField]
	private UltEvent _DisableEvent; //Field offset: 0x38
	[SerializeField]
	private UltEvent _DestroyEvent; //Field offset: 0x40

	public UltEvent AwakeEvent
	{
		 get { } //Length: 219
		 set { } //Length: 82
	}

	public UltEvent DestroyEvent
	{
		 get { } //Length: 219
		 set { } //Length: 82
	}

	public UltEvent DisableEvent
	{
		 get { } //Length: 219
		 set { } //Length: 82
	}

	public UltEvent EnableEvent
	{
		 get { } //Length: 219
		 set { } //Length: 82
	}

	public UltEvent StartEvent
	{
		 get { } //Length: 219
		 set { } //Length: 82
	}

	public LifeCycleEvents() { }

	public override void Awake() { }

	public UltEvent get_AwakeEvent() { }

	public UltEvent get_DestroyEvent() { }

	public UltEvent get_DisableEvent() { }

	public UltEvent get_EnableEvent() { }

	public UltEvent get_StartEvent() { }

	public override void OnDestroy() { }

	public override void OnDisable() { }

	public override void OnEnable() { }

	public void set_AwakeEvent(UltEvent value) { }

	public void set_DestroyEvent(UltEvent value) { }

	public void set_DisableEvent(UltEvent value) { }

	public void set_EnableEvent(UltEvent value) { }

	public void set_StartEvent(UltEvent value) { }

	public override void Start() { }

}

